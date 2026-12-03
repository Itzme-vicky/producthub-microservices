using ProductHub.Orders.Api.DTOs;

namespace ProductHub.Orders.Api.Services;

public interface IOrderService
{
    Task<List<OrderDto>> GetOrdersAsync(int userId, bool isAdmin);
    Task<OrderDto> GetByIdAsync(int id, int userId, bool isAdmin);
    Task<OrderDto> CreateAsync(int userId, string username, CreateOrderRequestDto request,
        CancellationToken cancellationToken);
}