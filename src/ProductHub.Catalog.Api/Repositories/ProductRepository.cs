using Microsoft.EntityFrameworkCore;
using ProductHub.Catalog.Api.Data;
using ProductHub.Catalog.Api.Entities;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ProductHub.Catalog.Api.Repositories;

public class ProductRepository(CatalogDbContext db) : IProductRepository
{
    public async Task<List<Product>> GetAllAsync() =>
        await db.Products
            .AsNoTracking()
            .Include(p => p.Category)
            .OrderBy(p => p.Id)
            .ToListAsync();

    public async Task<Product?> GetByIdAsync(int id) =>
        await db.Products
            .Include(p => p.Category)
            .FirstOrDefaultAsync(p => p.Id == id);

    public async Task<bool> NameExistsAsync(string name, int? excludeId = null) =>
        await db.Products.AnyAsync(p => p.Name == name && (excludeId == null || p.Id != excludeId));

    public async Task AddAsync(Product product) =>
        await db.Products.AddAsync(product);

    public void Remove(Product product) =>
        db.Products.Remove(product);

    public async Task SaveChangesAsync() =>
        await db.SaveChangesAsync();
}