using Moq;
using OrderingService.Application.DTOs;
using OrderingService.Application.Interfaces;
using OrderingService.Application.Services;
using OrderingService.Domain.Entities;
using OrderingService.Messaging;
using Xunit;

namespace OrderingService.Tests;

/// <summary>
/// Unit tests for OrderService (Application layer).
/// Uses Moq to isolate from infrastructure (DB, RabbitMQ).
/// </summary>
public class OrderServiceTests
{
    private readonly Mock<IOrderRepository> _repoMock = new();
    private readonly Mock<IRabbitMqPublisher> _publisherMock = new();

    private OrderService CreateService() => new(_repoMock.Object, _publisherMock.Object);

    // ── Create ──────────────────────────────────────────────────────────────

    [Fact]
    public async Task CreateOrder_ValidRequest_ReturnsOrderDto()
    {
        var dto = new CreateOrderDto { ProductId = 1, Quantity = 2, CustomerName = "Alice" };
        _repoMock.Setup(r => r.AddAsync(It.IsAny<Order>()))
                 .ReturnsAsync((Order o) => { o.Id = 42; return o; });

        var result = await CreateService().CreateAsync(dto);

        Assert.Equal(42, result.Id);
        Assert.Equal(1, result.ProductId);
        Assert.Equal(2, result.Quantity);
        Assert.Equal("Alice", result.CustomerName);
        Assert.Equal("Confirmed", result.Status);
    }

    [Fact]
    public async Task CreateOrder_ZeroQuantity_ThrowsArgumentException()
    {
        var dto = new CreateOrderDto { ProductId = 1, Quantity = 0, CustomerName = "Alice" };

        await Assert.ThrowsAsync<ArgumentException>(() => CreateService().CreateAsync(dto));
    }

    [Fact]
    public async Task CreateOrder_NegativeQuantity_ThrowsArgumentException()
    {
        var dto = new CreateOrderDto { ProductId = 1, Quantity = -5, CustomerName = "Alice" };

        await Assert.ThrowsAsync<ArgumentException>(() => CreateService().CreateAsync(dto));
    }

    [Fact]
    public async Task CreateOrder_EmptyCustomerName_ThrowsArgumentException()
    {
        var dto = new CreateOrderDto { ProductId = 1, Quantity = 1, CustomerName = "" };

        await Assert.ThrowsAsync<ArgumentException>(() => CreateService().CreateAsync(dto));
    }

    [Fact]
    public async Task CreateOrder_InvalidProductId_ThrowsArgumentException()
    {
        var dto = new CreateOrderDto { ProductId = 0, Quantity = 1, CustomerName = "Bob" };

        await Assert.ThrowsAsync<ArgumentException>(() => CreateService().CreateAsync(dto));
    }

    [Fact]
    public async Task CreateOrder_PublishesOrderCreatedEvent()
    {
        var dto = new CreateOrderDto { ProductId = 7, Quantity = 3, CustomerName = "Bob" };
        _repoMock.Setup(r => r.AddAsync(It.IsAny<Order>()))
                 .ReturnsAsync((Order o) => { o.Id = 1; return o; });

        await CreateService().CreateAsync(dto);

        _publisherMock.Verify(p => p.Publish(It.Is<OrderCreatedEvent>(e =>
            e.ProductId == 7 && e.Quantity == 3)), Times.Once);
    }

    [Fact]
    public async Task CreateOrder_DoesNotPublish_WhenValidationFails()
    {
        var dto = new CreateOrderDto { ProductId = 1, Quantity = 0, CustomerName = "Alice" };

        await Assert.ThrowsAsync<ArgumentException>(() => CreateService().CreateAsync(dto));

        _publisherMock.Verify(p => p.Publish(It.IsAny<OrderCreatedEvent>()), Times.Never);
    }

    // ── GetById ─────────────────────────────────────────────────────────────

    [Fact]
    public async Task GetById_ExistingOrder_ReturnsDto()
    {
        _repoMock.Setup(r => r.GetByIdAsync(5))
                 .ReturnsAsync(new Order { Id = 5, ProductId = 2, Quantity = 1, CustomerName = "Carol", Status = OrderStatus.Confirmed });

        var result = await CreateService().GetByIdAsync(5);

        Assert.NotNull(result);
        Assert.Equal(5, result!.Id);
        Assert.Equal("Confirmed", result.Status);
    }

    [Fact]
    public async Task GetById_NonExistingOrder_ReturnsNull()
    {
        _repoMock.Setup(r => r.GetByIdAsync(999)).ReturnsAsync((Order?)null);

        var result = await CreateService().GetByIdAsync(999);

        Assert.Null(result);
    }

    // ── GetAll ──────────────────────────────────────────────────────────────

    [Fact]
    public async Task GetAll_ReturnsAllOrders()
    {
        _repoMock.Setup(r => r.GetAllAsync()).ReturnsAsync(new List<Order>
        {
            new() { Id = 1, ProductId = 1, Quantity = 2, CustomerName = "Alice", Status = OrderStatus.Confirmed },
            new() { Id = 2, ProductId = 3, Quantity = 1, CustomerName = "Bob",   Status = OrderStatus.Pending }
        });

        var result = await CreateService().GetAllAsync();

        Assert.Equal(2, result.Count);
    }

    [Fact]
    public async Task GetAll_EmptyRepository_ReturnsEmptyList()
    {
        _repoMock.Setup(r => r.GetAllAsync()).ReturnsAsync(new List<Order>());

        var result = await CreateService().GetAllAsync();

        Assert.Empty(result);
    }
}
