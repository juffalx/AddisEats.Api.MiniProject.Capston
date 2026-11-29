
using AddisEats.Api.MiniProject.Capston.DTOs;
using AddisEats.Api.MiniProject.Capston.Models;
using AddisEats.Api.MiniProject.Capston.Services.OrderService;
using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/v1/orders")]
public class OrdersController : ControllerBase
{
    private readonly IOrderService _OrderService;

    public OrdersController(IOrderService orderService)
    {
        _OrderService = orderService;
    }

    [HttpGet("{id:int}", Name = "GetOrderById")]
    [ProducesResponseType(typeof(Order), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public IActionResult GetOrderById(int id)
    {
        var order = _OrderService.GetByID(id);

        if (order is null)
            return NotFound();

        return Ok(order);
    }

    [HttpPost]
    [ProducesResponseType(typeof(Order), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public IActionResult CreateOrder(CreateOrderRequest req)
    {
        var result = _OrderService.Add(req);

        if (result.IsSuccess)
        {
            return CreatedAtAction(
                nameof(GetOrderById),
                new { id = result.Value!.Id },
                result.Value
            );
        }

        return BadRequest(new
        {
            code = result.Error!.Code,
            message = result.Error.Message
        });
    }
}
