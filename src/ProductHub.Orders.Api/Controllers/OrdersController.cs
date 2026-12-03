using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ProductHub.Orders.Api.DTOs;
using ProductHub.Orders.Api.Exceptions;
using ProductHub.Orders.Api.Services;

namespace ProductHub.Orders.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class OrdersController(IOrderService service) : ControllerBase
{
    private int CurrentUserId =>
        int.TryParse(User.FindFirst("sub")?.Value, out var id)
            ? id
            : throw new UnauthorizedException("The token has no valid user id.");

    private bool IsAdmin => User.IsInRole("Admin");

    [HttpGet]
    public async Task<ActionResult<List<OrderDto>>> GetAll() =>
        Ok(await service.GetOrdersAsync(CurrentUserId, IsAdmin));

    [HttpGet("{id:int}")]
    public async Task<ActionResult<OrderDto>> GetById(int id) =>
        Ok(await service.GetByIdAsync(id, CurrentUserId, IsAdmin));

    [HttpPost]
    public async Task<ActionResult<OrderDto>> Create(
        CreateOrderRequestDto request, CancellationToken cancellationToken)
    {
        var created = await service.CreateAsync(
            CurrentUserId, User.Identity?.Name ?? "unknown", request, cancellationToken);

        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }
}