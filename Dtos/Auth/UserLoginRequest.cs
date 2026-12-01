using AddisEats.Api.MiniProject.Capston.Validation;

namespace AddisEats.Api.MiniProject.Capston.DTOs.Auth;

public record UserLoginRequest(
    [param: EthiopianMobile] string PhoneNumber,
    string Password
);