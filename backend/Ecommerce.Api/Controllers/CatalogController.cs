using Ecommerce.Api.Data;
using Ecommerce.Api.Dtos;
using Ecommerce.Api.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Ecommerce.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CatalogController(ApplicationDbContext db) : ControllerBase
{
    [HttpGet("categories")]
    public async Task<ActionResult<IReadOnlyCollection<CategoryDto>>> GetCategories(CancellationToken cancellationToken)
    {
        var categories = await db.Categories
            .AsNoTracking()
            .OrderBy(x => x.Name)
            .Select(x => new CategoryDto(x.Id, x.Name, x.Slug))
            .ToListAsync(cancellationToken);
        return Ok(categories);
    }

    [HttpGet("products")]
    public async Task<ActionResult<IReadOnlyCollection<ProductDto>>> GetProducts(
        [FromQuery] string? search,
        [FromQuery] int? categoryId,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20,
        CancellationToken cancellationToken = default)
    {
        page = Math.Max(1, page);
        pageSize = Math.Clamp(pageSize, 1, 100);

        var query = db.Products.AsNoTracking().Where(x => x.IsActive);
        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim();
            query = query.Where(x => x.Name.Contains(term) || x.Description.Contains(term));
        }
        if (categoryId.HasValue)
            query = query.Where(x => x.CategoryId == categoryId.Value);

        var products = await query
            .OrderByDescending(x => x.Id)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(x => new ProductDto(x.Id, x.Name, x.Slug, x.Description, x.Price, x.CompareAtPrice, x.StockQuantity, x.ImageUrl, x.Category.Name))
            .ToListAsync(cancellationToken);
        return Ok(products);
    }

    [HttpGet("products/{slug}")]
    public async Task<ActionResult<ProductDto>> GetProduct(string slug, CancellationToken cancellationToken)
    {
        var product = await db.Products.AsNoTracking()
            .Where(x => x.IsActive && x.Slug == slug)
            .Select(x => new ProductDto(x.Id, x.Name, x.Slug, x.Description, x.Price, x.CompareAtPrice, x.StockQuantity, x.ImageUrl, x.Category.Name))
            .FirstOrDefaultAsync(cancellationToken);
        return product is null ? NotFound() : Ok(product);
    }

    [HttpPost("products")]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<ProductDto>> CreateProduct(ProductUpsertRequest request, CancellationToken cancellationToken)
    {
        var category = await db.Categories.FindAsync([request.CategoryId], cancellationToken);
        if (category is null) return BadRequest("Category not found.");
        if (await db.Products.AnyAsync(x => x.Slug == request.Slug, cancellationToken)) return Conflict("A product with this slug already exists.");

        var product = new Product
        {
            Name = request.Name,
            Slug = request.Slug,
            Description = request.Description,
            Price = request.Price,
            CompareAtPrice = request.CompareAtPrice,
            StockQuantity = request.StockQuantity,
            ImageUrl = request.ImageUrl,
            CategoryId = request.CategoryId,
            IsActive = request.IsActive
        };
        db.Products.Add(product);
        await db.SaveChangesAsync(cancellationToken);
        return CreatedAtAction(nameof(GetProduct), new { slug = product.Slug },
            new ProductDto(product.Id, product.Name, product.Slug, product.Description, product.Price, product.CompareAtPrice, product.StockQuantity, product.ImageUrl, category.Name));
    }
}
