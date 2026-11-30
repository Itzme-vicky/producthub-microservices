using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ProductHub.Catalog.Api.DTOs;
using ProductHub.Catalog.Api.Services;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace ProductHub.Catalog.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class CategoriesController(ICategoryService service) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<List<CategoryDto>>> GetAll() =>
        Ok(await service.GetAllAsync());

    [HttpGet("{id:int}")]
    public async Task<ActionResult<CategoryDto>> GetById(int id) =>
        Ok(await service.GetByIdAsync(id));
}