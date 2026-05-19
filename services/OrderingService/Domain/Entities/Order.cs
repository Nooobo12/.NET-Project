namespace OrderingService.Domain.Entities;

public enum OrderStatus { Pending, Confirmed, Cancelled }

/// <summary>Represents a customer order.</summary>
public class Order
{
    public int Id { get; set; }

    /// <summary>ID of the product being ordered.</summary>
    public int ProductId { get; set; }

    /// <summary>Number of units ordered. Must be > 0.</summary>
    public int Quantity { get; set; }

    /// <summary>Customer name or identifier.</summary>
    public string CustomerName { get; set; } = "";

    /// <summary>Current status of the order.</summary>
    public OrderStatus Status { get; set; } = OrderStatus.Pending;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
