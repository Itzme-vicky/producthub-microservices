using Microsoft.EntityFrameworkCore;
using ProductHub.Orders.Api.Data;
using ProductHub.Orders.Api.Entities;

namespace ProductHub.Orders.Api.Repositories;

public class OrderRepository(OrdersDbContext db) : IOrderRepository
{
    public async Task<List<Order>> GetByUserAsync(int userId) =>
        await db.Orders
            .AsNoTracking()
            .Include(o => o.Items)
            .Where(o => o.UserId == userId)
            .OrderByDescending(o => o.Id)
            .ToListAsync();

    public async Task<List<Order>> GetAllAsync() =>
        await db.Orders
            .AsNoTracking()
            .Include(o => o.Items)
            .OrderByDescending(o => o.Id)
            .ToListAsync();

    public async Task<Order?> GetByIdAsync(int id) =>
        await db.Orders
            .AsNoTracking()
            .Include(o => o.Items)
            .FirstOrDefaultAsync(o => o.Id == id);

    public async Task AddAsync(Order order) =>
        await db.Orders.AddAsync(order);

    public async Task SaveChangesAsync() =>
        await db.SaveChangesAsync();
}