using AddisEats.Api.MiniProject.Capston.DTOs;
using AddisEats.Api.MiniProject.Capston.Services;
using AddisEats.Api.MiniProject.Capston.Services.MenuService;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AddisEats.Api.MiniProject.Capston.Controllers;

[Authorize]
[ApiController]
[Route("api/v1/menu/Create")]
public class MenuItemsController : ControllerBase
{
    private readonly MenuService _menuService;

    public MenuItemsController(MenuService menuService)
    {
        _menuService = menuService;
    }

    [Authorize(Policy = "VerifiedRestaurant")]
    [HttpPost("Create")]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public IActionResult Create([FromBody] CreateMenuItemRequest request)
    {
        var created = _menuService.Create(request);
        return CreatedAtAction(nameof(Create), new { id = created.Id }, created);
    }
}