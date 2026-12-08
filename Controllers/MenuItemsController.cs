using AddisEats.Api.MiniProject.Capston.DTOs;
using AddisEats.Api.MiniProject.Capston.Services.MenuService;
using AddisEats.Api.MiniProject.Capston.Services.FileStorage;
using AddisEats.Api.MiniProject.Capston.Datas;
using AddisEats.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AddisEats.Api.MiniProject.Capston.Controllers;

[Authorize]
[ApiController]
[Route("api/v1/menu/Create")]
public class MenuItemsController : ControllerBase
{
    private const long MaxPhotoBytes = 5 * 1024 * 1024;

    private static readonly string[] AllowedExtensions = { ".jpg", ".jpeg", ".png", ".webp" };

    private static readonly HashSet<string> AllowedContentTypes = new(StringComparer.OrdinalIgnoreCase)
    {
        "image/jpeg",
        "image/png",
        "image/webp"
    };

    private readonly IMenuService _menuService;
    private readonly IAuthorizationService _authorizationService;
    private readonly IFileStorage _fileStorage;

    public MenuItemsController(
        IMenuService menuService,
        IAuthorizationService authorizationService,
        IFileStorage fileStorage)
    {
        _menuService = menuService;
        _authorizationService = authorizationService;
        _fileStorage = fileStorage;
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

        return CreatedAtAction(
            nameof(Create),
            new { id = created.Id },
            created);
    }

    [Authorize(Roles = "Restaurant")]
    [HttpPost("/api/v1/menu-items/{id:int}/photo")]
    [Consumes("multipart/form-data")]
    [RequestSizeLimit(5 * 1024 * 1024)]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status413PayloadTooLarge)]
    public async Task<IActionResult> UploadMenuItemPhoto(
        int id,
        IFormFile? photo)
    {
        // 1. Check the uploaded photo.
        if (photo is null || photo.Length == 0)
            return BadRequest(new { code = "FILE_EMPTY", message = "The file is empty." });

        if (photo.Length > MaxPhotoBytes)
            return BadRequest(new { code = "FILE_TOO_LARGE", message = "Maximum size is 5 MB." });

        var ext = Path.GetExtension(photo.FileName).ToLowerInvariant();
        if (!AllowedExtensions.Contains(ext))
            return BadRequest(new { code = "FILE_TYPE_NOT_ALLOWED", message = "Only JPEG, PNG and WebP images are accepted." });

        if (!AllowedContentTypes.Contains(photo.ContentType))
            return BadRequest(new { code = "INVALID_CONTENT_TYPE", message = "Declared content type is not allowed." });

        // 2. Retrieve the menu item from server-side data.
        MenuItem? menuItem = Seed._MenuItems
            .FirstOrDefault(item => item.Id == id);

        if (menuItem is null)
            return NotFound();

        // 3. Check whether this restaurant owns the menu item.
        var authResult = await _authorizationService.AuthorizeAsync(
            User,
            menuItem,
            "MenuItemOwnerPolicy");

        if (!authResult.Succeeded)
            return Forbid();

        // 4. Create a storage filename.
        var storedName =
            $"{menuItem.Id}-{Path.GetFileName(photo.FileName)}";

        // 5. Open the uploaded photo stream.
        await using var photoStream = photo.OpenReadStream();

        // 6. Save the photo using Exercise 1's file-storage service.
        var savedName = await _fileStorage.SaveAsync(
            photoStream,
            storedName,
            HttpContext.RequestAborted);

        // 7. Return 201 Created.
        return StatusCode(
            StatusCodes.Status201Created,
            new
            {
                menuItemId = menuItem.Id,
                storedName = savedName
            });
    }
}