using AddisEats.Api.MiniProject.Capston.DTOs;
using AddisEats.Api.MiniProject.Capston.Models;
using AddisEats.Api.MiniProject.Capston.Datas;
using AddisEats.Api.MiniProject.Capston.Services.OrderService;
using AddisEats.Api.MiniProject.Capston.Services.FileStorage;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using Microsoft.AspNetCore.RateLimiting;
using AddisEats.Api.MiniProject.Capston.Services.ComplaintService;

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
    private readonly IFileStorage _fileStorage;
    private readonly IComplaintService _complaintService;

    public OrdersController(
        IOrderService orderService,
        IAuthorizationService authorizationService,
        IFileStorage fileStorage,
        IComplaintService complaintService)
    {
        _OrderService = orderService;
        _authorizationService = authorizationService;
        _fileStorage = fileStorage;
        _complaintService = complaintService;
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

    [Authorize]
    [HttpGet("{id:int}/confirmation-photo")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetConfirmationPhoto(int id)
    {
        var order = _OrderService.GetByID(id);

        if (order is null)
            return NotFound();

        var authResult = await _authorizationService.AuthorizeAsync(
            User, order, "OrderOwnerPolicy");

        if (!authResult.Succeeded)
            return Forbid();

        // Replace with `order.ConfirmationPhotoStoredName` once that property is added to Order
        var storedName = order.GetType()
            .GetProperty("ConfirmationPhotoStoredName")?
            .GetValue(order) as string;

        if (string.IsNullOrWhiteSpace(storedName))
            return NotFound();

        var stream = await _fileStorage.OpenAsync(storedName, HttpContext.RequestAborted);
        if (stream is null)
            return NotFound();

        var ext = Path.GetExtension(storedName).ToLowerInvariant();
        var contentType = ext switch
        {
            ".png" => "image/png",
            ".webp" => "image/webp",
            _ => "image/jpeg"
        };

        Response.Headers.CacheControl = "private, no-store";
        Response.Headers.XContentTypeOptions = "nosniff";

        return File(stream, contentType);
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

    [Authorize(Roles = "Restaurant")]
    [HttpPatch("{id:int}/status")]
    [ProducesResponseType(typeof(Order), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> UpdateStatus(int id, UpdateOrderStatusRequest req)
    {
        if (!Enum.TryParse<OrderStatus>(req.Status, true, out var status) ||
            !Enum.IsDefined(status))
        {
            return BadRequest(new { code = "Invalid_Status", message = "Status is not valid." });
        }

        var order = _OrderService.GetByID(id);

        if (order is null)
            return NotFound();

        var authResult = await _authorizationService.AuthorizeAsync(
            User, order, "OrderOwnerPolicy");

        if (!authResult.Succeeded)
            return Forbid();

        var result = _OrderService.UpdateStatus(id, status);

        if (!result.IsSuccess)
            return NotFound();

        return Ok(result.Value);
    }


    [Authorize(Roles = "Customer")]
    [HttpPost("{id:int}/complaints")]
    [ProducesResponseType(typeof(ComplaintDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> CreateComplaint(int id, CreateComplaintRequest req)
    {
        var order = _OrderService.GetByID(id);

        if (order is null)
            return NotFound();

        // Authorized against the order (Day 62): only its owner may complain about it.
        var authResult = await _authorizationService.AuthorizeAsync(
            User, order, "OrderOwnerPolicy");

        if (!authResult.Succeeded)
            return Forbid();

        var result = _complaintService.Add(id, req.Text.Trim());

        if (!result.IsSuccess)
            return BadRequest(new { code = result.Error!.Code, message = result.Error.Message });

        return CreatedAtAction(
            nameof(GetComplaint),
            new { id, complaintId = result.Value!.Id },
            ComplaintDto.From(result.Value));
    }

    [HttpGet("{id:int}/complaints/{complaintId:int}")]
    [ProducesResponseType(typeof(ComplaintDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetComplaint(int id, int complaintId)
    {
        var order = _OrderService.GetByID(id);

        if (order is null)
            return NotFound();

        var authResult = await _authorizationService.AuthorizeAsync(
            User, order, "OrderOwnerPolicy");

        if (!authResult.Succeeded)
            return Forbid();

        var complaint = _complaintService.GetById(complaintId);

        // A complaint that belongs to another order is "not found", never leaked.
        if (!complaint.IsSuccess || complaint.Value!.OrderId != id)
            return NotFound();

        return Ok(ComplaintDto.From(complaint.Value));
    }
}