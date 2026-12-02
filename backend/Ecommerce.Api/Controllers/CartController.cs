using System.Security.Claims;
using Ecommerce.Api.Data;
using Ecommerce.Api.Dtos;
using Ecommerce.Api.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Ecommerce.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class CartController(ApplicationDbContext db) : ControllerBase
{
    private string UserId => User.FindFirstValue(ClaimTypes.NameIdentifier)!;

    [HttpGet]
    public async Task<ActionResult<CartDto>> Get(CancellationToken cancellationToken)
    {
        var cart = await GetOrCreateCartAsync(cancellationToken);
        return Ok(await BuildCartDto(cart, cancellationToken));
    }

    [HttpPost("items")]
    public async Task<ActionResult<CartDto>> AddItem(AddCartItemRequest request, CancellationToken cancellationToken)
    {
        if (request.Quantity < 1) return BadRequest("Quantity must be at least one.");

        var cart = await GetOrCreateCartAsync(cancellationToken);
        var product = await db.Products.FirstOrDefaultAsync(x => x.Id == request.ProductId && x.IsActive, cancellationToken);
        if (product is null) return NotFound("Product not found.");

        var existing = await db.CartItems.FirstOrDefaultAsync(x => x.CartId == cart.Id && x.ProductId == product.Id, cancellationToken);
        var quantity = (existing?.Quantity ?? 0) + request.Quantity;
        if (quantity > product.StockQuantity) return BadRequest("The requested quantity exceeds available stock.");

        if (existing is null)
            db.CartItems.Add(new CartItem { CartId = cart.Id, ProductId = product.Id, Quantity = quantity });
        else
            existing.Quantity = quantity;

        await db.SaveChangesAsync(cancellationToken);
        return Ok(await BuildCartDto(cart, cancellationToken));
    }

    [HttpPut("items/{productId}")]
    public async Task<ActionResult<CartDto>> UpdateItem(int productId, UpdateCartItemRequest request, CancellationToken cancellationToken)
    {
        var cart = await GetOrCreateCartAsync(cancellationToken);
        var item = await db.CartItems.Include(x => x.Product)
            .FirstOrDefaultAsync(x => x.CartId == cart.Id && x.ProductId == productId, cancellationToken);
        if (item is null) return NotFound("Cart item not found.");

        if (request.Quantity <= 0)
            db.CartItems.Remove(item);
        else
        {
            if (request.Quantity > item.Product.StockQuantity) return BadRequest("The requested quantity exceeds available stock.");
            item.Quantity = request.Quantity;
        }

        await db.SaveChangesAsync(cancellationToken);
        return Ok(await BuildCartDto(cart, cancellationToken));
    }

    [HttpDelete("items/{productId}")]
    public async Task<ActionResult<CartDto>> RemoveItem(int productId, CancellationToken cancellationToken)
    {
        var cart = await GetOrCreateCartAsync(cancellationToken);
        var item = await db.CartItems.FirstOrDefaultAsync(x => x.CartId == cart.Id && x.ProductId == productId, cancellationToken);
        if (item is not null)
        {
            db.CartItems.Remove(item);
            await db.SaveChangesAsync(cancellationToken);
        }
        return Ok(await BuildCartDto(cart, cancellationToken));
    }

    [HttpPost("checkout")]
    public async Task<ActionResult<OrderDto>> Checkout(CheckoutRequest request, CancellationToken cancellationToken)
    {
        await using var transaction = await db.Database.BeginTransactionAsync(cancellationToken);
        var cart = await db.Carts.Include(x => x.Items).ThenInclude(x => x.Product)
            .FirstOrDefaultAsync(x => x.UserId == UserId, cancellationToken);
        if (cart is null || cart.Items.Count == 0) return BadRequest("The cart is empty.");

        foreach (var item in cart.Items)
        {
            if (!item.Product.IsActive) return BadRequest($"{item.Product.Name} is no longer available.");
            if (item.Quantity > item.Product.StockQuantity) return BadRequest($"Insufficient stock for {item.Product.Name}.");
        }

        var order = new Order
        {
            UserId = UserId,
            CustomerEmail = request.CustomerEmail,
            ShippingName = request.ShippingName,
            ShippingAddress = request.ShippingAddress,
            ShippingCity = request.ShippingCity,
            ShippingPostalCode = request.ShippingPostalCode,
            ShippingCountry = request.ShippingCountry,
            Total = cart.Items.Sum(x => x.Product.Price * x.Quantity),
            Status = OrderStatus.Pending
        };

        foreach (var item in cart.Items)
        {
            order.Items.Add(new OrderItem
            {
                ProductId = item.ProductId,
                ProductName = item.Product.Name,
                UnitPrice = item.Product.Price,
                Quantity = item.Quantity
            });
            item.Product.StockQuantity -= item.Quantity;
        }

        db.Orders.Add(order);
        db.CartItems.RemoveRange(cart.Items);
        await db.SaveChangesAsync(cancellationToken);
        await transaction.CommitAsync(cancellationToken);

        return Ok(new OrderDto(order.Id, order.Total, order.Status.ToString(), order.CreatedAt));
    }

    [HttpGet("orders")]
    public async Task<ActionResult<IReadOnlyCollection<OrderDto>>> GetOrders(CancellationToken cancellationToken)
    {
        var orders = await db.Orders.AsNoTracking()
            .Where(x => x.UserId == UserId)
            .OrderByDescending(x => x.CreatedAt)
            .Select(x => new OrderDto(x.Id, x.Total, x.Status.ToString(), x.CreatedAt))
            .ToListAsync(cancellationToken);
        return Ok(orders);
    }

    private async Task<Cart> GetOrCreateCartAsync(CancellationToken cancellationToken)
    {
        var cart = await db.Carts.FirstOrDefaultAsync(x => x.UserId == UserId, cancellationToken);
        if (cart is not null) return cart;
        cart = new Cart { UserId = UserId };
        db.Carts.Add(cart);
        await db.SaveChangesAsync(cancellationToken);
        return cart;
    }

    private async Task<CartDto> BuildCartDto(Cart cart, CancellationToken cancellationToken)
    {
        var items = await db.CartItems.AsNoTracking()
            .Where(x => x.CartId == cart.Id)
            .Select(x => new CartItemDto(x.ProductId, x.Product.Name, x.Product.ImageUrl, x.Product.Price, x.Quantity))
            .ToListAsync(cancellationToken);
        return new CartDto(items, items.Sum(x => x.UnitPrice * x.Quantity));
    }
}
