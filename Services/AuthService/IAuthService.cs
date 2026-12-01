using AddisEats.Api.MiniProject.Capston.DTOs.Auth;
using AddisEats.Api.MiniProject.Capston.Models;
using AddisEats.Api.MiniProject.Capston.Results;

namespace AddisEats.Api.MiniProject.Capston.Services.AuthService;

public interface IAuthService
{
    public Result<UserRegisterResponse> Register(UserRegisterRequest request);
    public Result<UserLoginResponse> Login(UserLoginRequest request);
    public Result<UserLoginResponse> Refresh(string refreshToken);
    public Result<bool> Logout(string refreshToken);
}