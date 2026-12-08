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

    private static readonly Dictionary<string, byte[][]> Signatures = new()
    {
        [".jpg"]  = new[] { new byte[] { 0xFF, 0xD8, 0xFF } },
        [".jpeg"] = new[] { new byte[] { 0xFF, 0xD8, 0xFF } },
        [".png"]  = new[] { new byte[] { 0x89, 0x50, 0x4E, 0x47 } },
        [".webp"] = new[] { new byte[] { 0x52, 0x49, 0x46, 0x46 } }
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

        // 4. Open the uploaded photo stream, read header, and rewind position to 0.
        await using var photoStream = photo.OpenReadStream();
        var header = new byte[8];
        var bytesRead = await photoStream.ReadAsync(header.AsMemory(0, 8), HttpContext.RequestAborted);
        photoStream.Position = 0;

        var validSignature = Signatures.TryGetValue(ext, out var expectedSignatures) &&
            expectedSignatures.Any(sig => bytesRead >= sig.Length && header.Take(sig.Length).SequenceEqual(sig));

        if (!validSignature)
            return BadRequest(new { code = "INVALID_FILE_SIGNATURE", message = "File contents do not match a valid image signature." });

        // 5. Capture any existing photo name so we can clean up the old file on replacement.
        var previousStoredName = menuItem.PhotoStoredName;

        // 6. Generate a GUID storage filename and keep original filename for display.
        var originalFileName = Path.GetFileName(photo.FileName);
        var storedName = $"{Guid.NewGuid():N}{ext}";

        // 7. Delete the previous photo file before saving the new one.
        if (!string.IsNullOrWhiteSpace(previousStoredName))
        {
            await _fileStorage.DeleteAsync(previousStoredName, HttpContext.RequestAborted);
        }

        // 8. Save the photo using Exercise 1's file-storage service.
        var savedName = await _fileStorage.SaveAsync(
            photoStream,
            storedName,
            HttpContext.RequestAborted);

        menuItem.PhotoStoredName = savedName;
        menuItem.PhotoOriginalName = originalFileName;

        // 9. Return 201 Created with Location header pointing to the read endpoint.
        var locationUrl = Url.Action(
            nameof(GetMenuItemPhoto),
            values: new { id = menuItem.Id })
            ?? $"/api/v1/menu-items/{menuItem.Id}/photo";

        Response.Headers.Location = locationUrl;

        return StatusCode(
            StatusCodes.Status201Created,
            new
            {
                menuItemId = menuItem.Id,
                storedName = savedName,
                originalFileName
            });
    }

    [AllowAnonymous]
    [HttpGet("/api/v1/menu-items/{id:int}/photo")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetMenuItemPhoto(int id)
    {
        MenuItem? menuItem = Seed._MenuItems
            .FirstOrDefault(item => item.Id == id);

        if (menuItem is null || string.IsNullOrWhiteSpace(menuItem.PhotoStoredName))
            return NotFound();

        var stream = await _fileStorage.OpenAsync(
            menuItem.PhotoStoredName,
            HttpContext.RequestAborted);

        if (stream is null)
            return NotFound();

        var ext = Path.GetExtension(menuItem.PhotoStoredName).ToLowerInvariant();
        var contentType = ext switch
        {
            ".png" => "image/png",
            ".webp" => "image/webp",
            _ => "image/jpeg"
        };

        Response.Headers.CacheControl = "public, max-age=604800";
        Response.Headers.XContentTypeOptions = "nosniff";

        return File(stream, contentType);
    }
}