using Microsoft.EntityFrameworkCore;
using OrderingService.Application.Interfaces;
using OrderingService.Domain.Entities;

namespace OrderingService.Infrastructure.Persistence;

public class OrderRepository(OrderingDbContext db) : IOrderRepository
{
    public Task<List<Order>> GetAllAsync() =>
        db.Orders.OrderByDescending(o => o.CreatedAt).ToListAsync();

    public Task<Order?> GetByIdAsync(int id) =>
        db.Orders.FirstOrDefaultAsync(o => o.Id == id);

    public async Task<Order> AddAsync(Order order)
    {
        db.Orders.Add(order);
        await db.SaveChangesAsync();
        return order;
    }
}
