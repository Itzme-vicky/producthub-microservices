using ProductHub.Catalog.Api.DTOs;
using ProductHub.Catalog.Api.Entities;
using ProductHub.Catalog.Api.Exceptions;
using ProductHub.Catalog.Api.Repositories;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ProductHub.Catalog.Api.Services;

public class CategoryService(ICategoryRepository categories) : ICategoryService
{
    public async Task<List<CategoryDto>> GetAllAsync()
    {
        var list = await categories.GetAllAsync();
        return list.Select(ToDto).ToList();
    }

    public async Task<CategoryDto> GetByIdAsync(int id)
    {
        var category = await categories.GetByIdAsync(id)
            ?? throw new NotFoundException($"Category {id} was not found.");

        return ToDto(category);
    }

    private static CategoryDto ToDto(Category c) => new() { Id = c.Id, Name = c.Name };
}