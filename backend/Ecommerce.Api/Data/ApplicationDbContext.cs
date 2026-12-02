using Ecommerce.Api.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace Ecommerce.Api.Data;

public class ApplicationUser : IdentityUser
{
}

public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
    : IdentityDbContext<ApplicationUser>(options)
{
    public DbSet<Category> Categories => Set<Category>();
    public DbSet<Product> Products => Set<Product>();
    public DbSet<Cart> Carts => Set<Cart>();
    public DbSet<CartItem> CartItems => Set<CartItem>();
    public DbSet<Order> Orders => Set<Order>();
    public DbSet<OrderItem> OrderItems => Set<OrderItem>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Category>(entity =>
        {
            entity.HasIndex(x => x.Slug).IsUnique();
            entity.Property(x => x.Name).HasMaxLength(100);
            entity.Property(x => x.Slug).HasMaxLength(100);
        });

        modelBuilder.Entity<Product>(entity =>
        {
            entity.HasIndex(x => x.Slug).IsUnique();
            entity.Property(x => x.Name).HasMaxLength(200);
            entity.Property(x => x.Slug).HasMaxLength(200);
            entity.Property(x => x.Price).HasPrecision(18, 2);
            entity.Property(x => x.CompareAtPrice).HasPrecision(18, 2);
            entity.HasOne(x => x.Category).WithMany(x => x.Products).HasForeignKey(x => x.CategoryId);
        });

        modelBuilder.Entity<Cart>(entity =>
        {
            entity.HasIndex(x => x.UserId).IsUnique();
            entity.Property(x => x.UserId).HasMaxLength(450);
        });

        modelBuilder.Entity<CartItem>(entity =>
        {
            entity.HasIndex(x => new { x.CartId, x.ProductId }).IsUnique();
            entity.Property(x => x.Quantity).IsRequired();
        });

        modelBuilder.Entity<Order>(entity =>
        {
            entity.Property(x => x.Total).HasPrecision(18, 2);
            entity.Property(x => x.UserId).HasMaxLength(450);
        });

        modelBuilder.Entity<OrderItem>(entity =>
        {
            entity.Property(x => x.ProductName).HasMaxLength(200);
            entity.Property(x => x.UnitPrice).HasPrecision(18, 2);
        });

        modelBuilder.Entity<IdentityRole>().HasData(
            new IdentityRole { Id = "ecommerce-admin-role", Name = "Admin", NormalizedName = "ADMIN" },
            new IdentityRole { Id = "ecommerce-customer-role", Name = "Customer", NormalizedName = "CUSTOMER" });

        modelBuilder.Entity<Category>().HasData(
            new Category { Id = 1, Name = "New Arrivals", Slug = "new-arrivals" },
            new Category { Id = 2, Name = "Accessories", Slug = "accessories" });

        modelBuilder.Entity<Product>().HasData(
            new Product
            {
                Id = 1,
                Name = "Essential Cotton Tee",
                Slug = "essential-cotton-tee",
                Description = "A soft everyday cotton tee designed for comfort.",
                Price = 28m,
                StockQuantity = 50,
                CategoryId = 1,
                IsActive = true,
                ImageUrl = "/next.svg"
            },
            new Product
            {
                Id = 2,
                Name = "Everyday Carry Bag",
                Slug = "everyday-carry-bag",
                Description = "A versatile bag for work, travel, and weekends.",
                Price = 64m,
                CompareAtPrice = 80m,
                StockQuantity = 25,
                CategoryId = 2,
                IsActive = true,
                ImageUrl = "/globe.svg"
            });
    }
}
