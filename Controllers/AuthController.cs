using AddisEats.Api.MiniProject.Capston.DTOs.Auth;
using AddisEats.Api.MiniProject.Capston.Services.AuthService;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

[EnableRateLimiting("auth")]
[Authorize]
[ApiController]
[Route("api/v1/auth")]
public class AuthController : ControllerBase
{
    private readonly IAuthService _authService;

    public AuthController(IAuthService authService)
    {
        _authService = authService;
    }

    [AllowAnonymous]
    [HttpPost("register")]
    public IActionResult Register(UserRegisterRequest request)
    {
        var result = _authService.Register(request);

        if (!result.IsSuccess)
        {
            return Conflict(result.Error);
        }

        return StatusCode(201, result.Value);
    }

    [AllowAnonymous]
    [HttpPost("login")]
    public IActionResult Login(UserLoginRequest request)
    {
        var result = _authService.Login(request);

        if (!result.IsSuccess)
        {
            return Unauthorized(result.Error);
        }

        return Ok(result.Value);
    }

    [HttpPost("refresh")]
    public IActionResult Refresh(UserRefreshRequest request)
    {
        var result = _authService.Refresh(request.RefreshToken);

        if (!result.IsSuccess)
        {
            return Unauthorized(result.Error);
        }

        return Ok(result.Value);
    }


    [HttpPost("logout")]
    public IActionResult Logout(UserLogoutRequest request)
    {
        var result = _authService.Logout(request.RefreshToken);

        if (!result.IsSuccess)
        {
            return Unauthorized(result.Error);
        }

        return Ok();
    }
}