using OrderingService.Application.DTOs;
using OrderingService.Application.Interfaces;
using OrderingService.Domain.Entities;
using OrderingService.Messaging;

namespace OrderingService.Application.Services;

/// <summary>Application service encapsulating all order business logic.</summary>
public class OrderService(IOrderRepository repo, IRabbitMqPublisher publisher)
{
    /// <summary>Returns all orders.</summary>
    public async Task<List<OrderDto>> GetAllAsync()
    {
        var orders = await repo.GetAllAsync();
        return orders.Select(Map).ToList();
    }

    /// <summary>Returns a single order by ID, or null if not found.</summary>
    public async Task<OrderDto?> GetByIdAsync(int id)
    {
        var order = await repo.GetByIdAsync(id);
        return order == null ? null : Map(order);
    }

    /// <summary>
    /// Places a new order. Validates input, persists to DB,
    /// and publishes an OrderCreatedEvent to RabbitMQ.
    /// </summary>
    public async Task<OrderDto> CreateAsync(CreateOrderDto dto)
    {
        if (dto.Quantity <= 0)
            throw new ArgumentException("Quantity must be greater than zero.");

        if (string.IsNullOrWhiteSpace(dto.CustomerName))
            throw new ArgumentException("Customer name is required.");

        if (dto.ProductId <= 0)
            throw new ArgumentException("A valid ProductId is required.");

        var order = new Order
        {
            ProductId = dto.ProductId,
            Quantity = dto.Quantity,
            CustomerName = dto.CustomerName.Trim(),
            Status = OrderStatus.Confirmed
        };

        var created = await repo.AddAsync(order);

        publisher.Publish(new OrderCreatedEvent(created.ProductId, created.Quantity));

        return Map(created);
    }

    private static OrderDto Map(Order o) => new()
    {
        Id = o.Id,
        ProductId = o.ProductId,
        Quantity = o.Quantity,
        CustomerName = o.CustomerName,
        Status = o.Status.ToString(),
        CreatedAt = o.CreatedAt
    };
}
