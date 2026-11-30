using Microsoft.EntityFrameworkCore;
using ProductHub.Catalog.Api.Data;
using ProductHub.Catalog.Api.Entities;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ProductHub.Catalog.Api.Repositories;

public class CategoryRepository(CatalogDbContext db) : ICategoryRepository
{
    public async Task<List<Category>> GetAllAsync() =>
        await db.Categories.AsNoTracking().OrderBy(c => c.Name).ToListAsync();

    public async Task<Category?> GetByIdAsync(int id) =>
        await db.Categories.AsNoTracking().FirstOrDefaultAsync(c => c.Id == id);

    public async Task<bool> ExistsAsync(int id) =>
        await db.Categories.AnyAsync(c => c.Id == id);
}