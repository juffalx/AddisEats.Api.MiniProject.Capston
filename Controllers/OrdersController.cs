using AddisEats.Api.MiniProject.Capston.DTOs;
using AddisEats.Api.MiniProject.Capston.Models;
using AddisEats.Api.MiniProject.Capston.Services.OrderService;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

/// <summary>
/// Provides endpoints for retrieving and creating customer orders.
/// </summary>
[Authorize]
[ApiController]
[Route("api/v1/orders")]
[Tags("Orders")]
public class OrdersController : ControllerBase
{
    private readonly IOrderService _OrderService;
    private readonly IAuthorizationService _authorizationService;

    public OrdersController(
        IOrderService orderService,
        IAuthorizationService authorizationService)
    {
        _OrderService = orderService;
        _authorizationService = authorizationService;
    }

    /// <summary>
    /// Retrieves an order using its unique identifier.
    /// </summary>
    /// <param name="id">The unique identifier of the order.</param>
    /// <returns>The requested order.</returns>
    /// <response code="200">Returns the requested order.</response>
    /// <response code="401">The caller is not authenticated.</response>
    /// <response code="403">The caller is not authorized to view this order.</response>
    /// <response code="404">The order was not found.</response>
    [HttpGet("{id:int}", Name = "GetOrderById")]
    [ProducesResponseType(typeof(Order), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetOrderById(int id)
    {
        var order = _OrderService.GetByID(id);

        if (order is null)
            return NotFound();

        var authResult = await _authorizationService.AuthorizeAsync(User, order, "OrderOwnerPolicy");
        if (!authResult.Succeeded)
            return Forbid();

        return Ok(order);
    }

    /// <summary>
    /// Creates a new customer order.
    /// </summary>
    /// <param name="req">The order information submitted by the customer.</param>
    /// <returns>The newly created order.</returns>
    /// <response code="201">The order was successfully created.</response>
    /// <response code="400">The order request was invalid or could not be processed.</response>
    [HttpPost]
    [ProducesResponseType(typeof(Order), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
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