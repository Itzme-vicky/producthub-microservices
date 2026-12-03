using ProductHub.Orders.Api.Clients;
using ProductHub.Orders.Api.DTOs;
using ProductHub.Orders.Api.Entities;
using ProductHub.Orders.Api.Exceptions;
using ProductHub.Orders.Api.Repositories;

namespace ProductHub.Orders.Api.Services;

public class OrderService(IOrderRepository orders, ICatalogClient catalog) : IOrderService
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

        if (order is null || (!isAdmin && order.UserId != userId))
            throw new NotFoundException($"Order {id} was not found.");

        return ToDto(order);
    }

    public async Task<OrderDto> CreateAsync(int userId, string username,
        CreateOrderRequestDto request, CancellationToken cancellationToken)
    {
        // The same product twice in one request becomes one line
        var lines = request.Items
            .GroupBy(i => i.ProductId)
            .Select(g => new { ProductId = g.Key, Quantity = g.Sum(x => x.Quantity) })
            .ToList();

        var items = new List<OrderItem>();

        foreach (var line in lines)
        {
            var product = await catalog.GetProductAsync(line.ProductId, cancellationToken)
                ?? throw new BadRequestException($"Product {line.ProductId} does not exist.");

            if (product.Stock < line.Quantity)
                throw new BadRequestException(
                    $"Not enough stock for '{product.Name}'. Available: {product.Stock}, requested: {line.Quantity}.");

            items.Add(new OrderItem
            {
                ProductId = product.Id,
                ProductName = product.Name,
                UnitPrice = product.Price,
                Quantity = line.Quantity
            });
        }

        var order = new Order
        {
            UserId = userId,
            Username = username,
            CreatedAtUtc = DateTime.UtcNow,
            Status = OrderStatus.Pending,
            Items = items,
            TotalAmount = items.Sum(i => i.UnitPrice * i.Quantity)
        };

        await orders.AddAsync(order);
        await orders.SaveChangesAsync();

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