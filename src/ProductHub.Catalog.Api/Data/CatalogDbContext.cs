using Microsoft.EntityFrameworkCore;
using ProductHub.Catalog.Api.Entities;
using System.Reflection.Emit;

namespace ProductHub.Catalog.Api.Data;

public class CatalogDbContext(DbContextOptions<CatalogDbContext> options) : DbContext(options)
{
    public DbSet<Category> Categories => Set<Category>();
    public DbSet<Product> Products => Set<Product>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Category>(e =>
        {
            e.Property(c => c.Name).IsRequired().HasMaxLength(100);
            e.HasData(
                new Category { Id = 1, Name = "Electronics" },
                new Category { Id = 2, Name = "Accessories" },
                new Category { Id = 3, Name = "Furniture" });
        });

        modelBuilder.Entity<Product>(e =>
        {
            e.Property(p => p.Name).IsRequired().HasMaxLength(150);
            e.Property(p => p.Description).HasMaxLength(500);
            e.Property(p => p.Price).HasPrecision(18, 2);
            e.HasIndex(p => p.Name).IsUnique();
            e.HasOne(p => p.Category)
             .WithMany(c => c.Products)
             .HasForeignKey(p => p.CategoryId);
            e.HasData(
                new Product { Id = 1, Name = "Laptop", Description = "14 inch laptop", Price = 55000, Stock = 10, CategoryId = 1 },
                new Product { Id = 2, Name = "Mobile", Description = "5G smartphone", Price = 20000, Stock = 25, CategoryId = 1 },
                new Product { Id = 3, Name = "Mouse", Description = "Wireless mouse", Price = 500, Stock = 100, CategoryId = 2 },
                new Product { Id = 4, Name = "Keyboard", Description = "Mechanical keyboard", Price = 2500, Stock = 40, CategoryId = 2 });
        });
    }
}