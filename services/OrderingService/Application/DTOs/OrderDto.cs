namespace OrderingService.Application.DTOs;

/// <summary>Read model returned to API consumers.</summary>
public class OrderDto
{
    public int Id { get; set; }
    public int ProductId { get; set; }
    public int Quantity { get; set; }
    public string CustomerName { get; set; } = "";
    public string Status { get; set; } = "";
    public DateTime CreatedAt { get; set; }
}

/// <summary>Payload for placing a new order.</summary>
public class CreateOrderDto
{
    /// <summary>ID of the product to order.</summary>
    public int ProductId { get; set; }

    /// <summary>Number of units. Must be greater than zero.</summary>
    public int Quantity { get; set; }

    /// <summary>Name of the customer placing the order.</summary>
    public string CustomerName { get; set; } = "";
}
