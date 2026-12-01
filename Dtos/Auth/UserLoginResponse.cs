using AddisEats.Api.MiniProject.Capston.Models;

namespace AddisEats.Api.MiniProject.Capston.DTOs.Auth;

public record UserLoginResponse(
    int Id,
    string AccessToken,
    string RefreshToken,
    UserRole Role
);