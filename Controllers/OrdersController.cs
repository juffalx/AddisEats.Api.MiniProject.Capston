
using AddisEats.Api.MiniProject.Capston.DTOs;
using AddisEats.Api.MiniProject.Capston.Models;
using AddisEats.Api.MiniProject.Capston.Datas;
using AddisEats.Api.MiniProject.Capston.Services.OrderService;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using Microsoft.AspNetCore.RateLimiting;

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

        var authResult = await _authorizationService.AuthorizeAsync(
            User, order, "OrderOwnerPolicy");

        if (!authResult.Succeeded)
            return Forbid();

        return Ok(order);
    }

    [Authorize(Roles = "Customer")]
    [EnableRateLimiting("orders")]
    [HttpPost]
    [ProducesResponseType(typeof(Order), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public IActionResult CreateOrder(CreateOrderRequest req)
    {
        // Get the authenticated user's ID from the JWT
        var userIdValue =
            User.FindFirstValue(ClaimTypes.NameIdentifier)
            ?? User.FindFirstValue("sub");
        if (!int.TryParse(userIdValue, out var customerId))
            return Unauthorized();

        // Find the authenticated customer in our user store
        var customer = Seed._User.FirstOrDefault(u => u.Id == customerId);

        if (customer is null || customer.Role != UserRole.Customer)
            return Forbid();

        // Pass the verified customer to the service
        var result = _OrderService.Add(req, customer);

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
