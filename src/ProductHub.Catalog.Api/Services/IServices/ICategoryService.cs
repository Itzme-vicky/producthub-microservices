using ProductHub.Catalog.Api.DTOs;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace ProductHub.Catalog.Api.Services;

public interface ICategoryService
{
    Task<List<CategoryDto>> GetAllAsync();
    Task<CategoryDto> GetByIdAsync(int id);
}