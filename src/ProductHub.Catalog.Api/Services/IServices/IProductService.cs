using ProductHub.Catalog.Api.DTOs;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace ProductHub.Catalog.Api.Services;

public interface IProductService
{
    Task<List<ProductDto>> GetAllAsync();
    Task<ProductDto> GetByIdAsync(int id);
    Task<ProductDto> CreateAsync(ProductSaveDto dto);
    Task UpdateAsync(int id, ProductSaveDto dto);
    Task DeleteAsync(int id);
}