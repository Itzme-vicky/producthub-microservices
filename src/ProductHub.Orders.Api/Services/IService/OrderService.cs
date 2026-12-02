using ProductHub.Orders.Api.DTOs;
using ProductHub.Orders.Api.Entities;
using ProductHub.Orders.Api.Exceptions;
using ProductHub.Orders.Api.Repositories;

namespace ProductHub.Orders.Api.Services;

public class OrderService(IOrderRepository orders) : IOrderService
{
    public async Task<List<OrderDto>> GetOrdersAsync(int userId, bool isAdmin)
    {
        var list = isAdmin
            ? await orders.GetAllAsync()
            : await orders.GetByUserAsync(userId);

        return list.Select(ToDto).ToList();
    }

    public async Task<OrderDto> GetByIdAsync(int id, int userId, bool isAdmin)
    {
        var order = await orders.GetByIdAsync(id);

        // Someone else's order looks exactly like a missing one
        if (order is null || (!isAdmin && order.UserId != userId))
            throw new NotFoundException($"Order {id} was not found.");

        return ToDto(order);
    }

    private static OrderDto ToDto(Order o) => new()
    {
        Id = o.Id,
        UserId = o.UserId,
        Username = o.Username,
        CreatedAtUtc = o.CreatedAtUtc,
        Status = o.Status.ToString(),
        TotalAmount = o.TotalAmount,
        Items = o.Items.Select(i => new OrderItemDto
        {
            ProductId = i.ProductId,
            ProductName = i.ProductName,
            UnitPrice = i.UnitPrice,
            Quantity = i.Quantity,
            LineTotal = i.UnitPrice * i.Quantity
        }).ToList()
    };
}