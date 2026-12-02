using ProductHub.Orders.Api.Entities;

namespace ProductHub.Orders.Api.Repositories;

public interface IOrderRepository
{
    Task<List<Order>> GetByUserAsync(int userId);
    Task<List<Order>> GetAllAsync();
    Task<Order?> GetByIdAsync(int id);
    Task AddAsync(Order order);
    Task SaveChangesAsync();
}