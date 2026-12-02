namespace Ecommerce.Api.Dtos;

public record ProductDto(int Id, string Name, string Slug, string Description, decimal Price, decimal? CompareAtPrice, int StockQuantity, string? ImageUrl, string Category);

public record CategoryDto(int Id, string Name, string Slug);

public record CartItemDto(int ProductId, string ProductName, string? ImageUrl, decimal UnitPrice, int Quantity);

public record CartDto(IReadOnlyCollection<CartItemDto> Items, decimal Total);

public record AddCartItemRequest(int ProductId, int Quantity);

public record UpdateCartItemRequest(int Quantity);

public record CheckoutRequest(string CustomerEmail, string ShippingName, string ShippingAddress, string ShippingCity, string ShippingPostalCode, string ShippingCountry);

public record OrderDto(int Id, decimal Total, string Status, DateTimeOffset CreatedAt);

public record RegisterRequest(string Email, string Password);

public record LoginRequest(string Email, string Password);

public record AuthResponse(string AccessToken, DateTimeOffset ExpiresAt);

public record ProductUpsertRequest(string Name, string Slug, string Description, decimal Price, decimal? CompareAtPrice, int StockQuantity, string? ImageUrl, int CategoryId, bool IsActive);
