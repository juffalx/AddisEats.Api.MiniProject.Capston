using AddisEats.Api.MiniProject.Capston.Models;

namespace AddisEats.Api.MiniProject.Capston.DTOs.Auth;

public record UserRegisterResponse(
    int Id,
    string PhoneNumber,
    UserRole Role
);