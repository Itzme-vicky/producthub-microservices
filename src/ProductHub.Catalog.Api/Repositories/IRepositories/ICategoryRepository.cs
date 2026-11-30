using ProductHub.Catalog.Api.Entities;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace ProductHub.Catalog.Api.Repositories;

public interface ICategoryRepository
{
    Task<List<Category>> GetAllAsync();
    Task<Category?> GetByIdAsync(int id);
    Task<bool> ExistsAsync(int id);
}