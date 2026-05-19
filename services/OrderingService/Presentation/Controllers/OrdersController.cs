using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OrderingService.Application.DTOs;
using OrderingService.Application.Services;

namespace OrderingService.Presentation.Controllers;

/// <summary>Manages customer orders.</summary>
[ApiController]
[Route("api/orders")]
[Produces("application/json")]
public class OrdersController(OrderService orderService) : ControllerBase
{
    /// <summary>Returns all orders. Requires Admin role.</summary>
    [HttpGet]
    [Authorize(Roles = "Admin")]
    [ProducesResponseType(typeof(List<OrderDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> GetAll() => Ok(await orderService.GetAllAsync());

    /// <summary>Returns a single order by ID. Requires Admin role.</summary>
    /// <param name="id">The order ID.</param>
    [HttpGet("{id:int}")]
    [Authorize(Roles = "Admin")]
    [ProducesResponseType(typeof(OrderDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> GetById(int id)
    {
        var order = await orderService.GetByIdAsync(id);
        return order == null ? NotFound() : Ok(order);
    }

    /// <summary>Places a new order and publishes an OrderCreatedEvent to RabbitMQ.</summary>
    /// <param name="dto">Order creation payload.</param>
    [HttpPost]
    [Authorize]
    [ProducesResponseType(typeof(OrderDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> Create([FromBody] CreateOrderDto dto)
    {
        var order = await orderService.CreateAsync(dto);
        return CreatedAtAction(nameof(GetById), new { id = order.Id }, order);
    }
}
