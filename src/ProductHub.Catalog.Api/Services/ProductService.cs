using ProductHub.Catalog.Api.DTOs;
using ProductHub.Catalog.Api.Entities;
using ProductHub.Catalog.Api.Exceptions;
using ProductHub.Catalog.Api.Repositories;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ProductHub.Catalog.Api.Services;

public class ProductService(IProductRepository products, ICategoryRepository categories) : IProductService
{
    public async Task<List<ProductDto>> GetAllAsync()
    {
        var list = await products.GetAllAsync();
        return list.Select(ToDto).ToList();
    }

    public async Task<ProductDto> GetByIdAsync(int id)
    {
        var product = await products.GetByIdAsync(id)
            ?? throw new NotFoundException($"Product {id} was not found.");

        return ToDto(product);
    }

    public async Task<ProductDto> CreateAsync(ProductSaveDto dto)
    {
        var name = dto.Name.Trim();

        if (!await categories.ExistsAsync(dto.CategoryId))
            throw new BadRequestException("Category does not exist.");

        if (await products.NameExistsAsync(name))
            throw new ConflictException($"A product named '{name}' already exists.");

        var product = new Product
        {
            Name = name,
            Description = dto.Description,
            Price = dto.Price,
            Stock = dto.Stock,
            CategoryId = dto.CategoryId
        };

        await products.AddAsync(product);
        await products.SaveChangesAsync();

        var created = await products.GetByIdAsync(product.Id);
        return ToDto(created!);
    }

    public async Task UpdateAsync(int id, ProductSaveDto dto)
    {
        var product = await products.GetByIdAsync(id)
            ?? throw new NotFoundException($"Product {id} was not found.");

        var name = dto.Name.Trim();

        if (!await categories.ExistsAsync(dto.CategoryId))
            throw new BadRequestException("Category does not exist.");

        if (await products.NameExistsAsync(name, id))
            throw new ConflictException($"A product named '{name}' already exists.");

        product.Name = name;
        product.Description = dto.Description;
        product.Price = dto.Price;
        product.Stock = dto.Stock;
        product.CategoryId = dto.CategoryId;

        await products.SaveChangesAsync();
    }

    public async Task DeleteAsync(int id)
    {
        var product = await products.GetByIdAsync(id)
            ?? throw new NotFoundException($"Product {id} was not found.");

        products.Remove(product);
        await products.SaveChangesAsync();
    }

    private static ProductDto ToDto(Product p) => new()
    {
        Id = p.Id,
        Name = p.Name,
        Description = p.Description,
        Price = p.Price,
        Stock = p.Stock,
        CategoryId = p.CategoryId,
        CategoryName = p.Category?.Name ?? string.Empty
    };
}