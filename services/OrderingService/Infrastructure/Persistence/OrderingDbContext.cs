using Microsoft.EntityFrameworkCore;
using OrderingService.Domain.Entities;

namespace OrderingService.Infrastructure.Persistence;

public class OrderingDbContext(DbContextOptions<OrderingDbContext> options) : DbContext(options)
{
    public DbSet<Order> Orders => Set<Order>();
}
