using AddisEats.Api.MiniProject.Capston.Datas;
using AddisEats.Api.MiniProject.Capston.DTOs.Auth;
using AddisEats.Api.MiniProject.Capston.Models;
using AddisEats.Api.MiniProject.Capston.Results;
using Microsoft.AspNetCore.Identity;

namespace AddisEats.Api.MiniProject.Capston.Services.AuthService;

public class AuthService : IAuthService
{
    private readonly IPasswordHasher<User> _passwordhasher;
    public AuthService(IPasswordHasher<User> passwordHasher)
    {
        _passwordhasher = passwordHasher;
    }

    public Result<UserRegisterResponse> Register(UserRegisterRequest request)
    {


        // 1 የተላከው ስልክ ቁጥር ከ data ውስጥ ካሉት ስልክ ቁጥር ውስጥ አለ ወይስ የለም ቅድሚያ ቼክ መደረግ ያለበት ነገር
        bool phoneExist = Seed._User.Any(
                user => user.PhoneNumber == request.PhoneNumber
            );

        //2, phoneExist ተጠቅመን ስልኩ ካለ ይሄ ስልክ ተመዝግቧ እና login አድርግ ሚል ነገር ይመልስ
        if (phoneExist)
        {
            return Result<UserRegisterResponse>.Failure(
            new Error() { Code = "User.PhoneAlreadyExists", Message = "This phone number is already registered. Please log in." });
        }
        ;

        //3, create user object ምክንያቱም IPasswordHasher<T> ስለሆነ እና HashedPassword method ደግሞ T ውስጥ የገባውን ስለሚቀበል inject  

        var user = new User()
        {
            Id = Seed._User.Max(u => u.Id) + 1,
            PhoneNumber = request.PhoneNumber,
        };

        //4, HashedPassword ሚል hash password ሚቀበል string variable create እናደርጋለን
        var HashedPassword = _passwordhasher.HashPassword(user, request.Password);

        //5,  update user hashes property data
        user.PasswordHash = HashedPassword;

        //6, update Seed
        Seed._User.Add(
            user
        );
        // Test does written hashed or plain texts
        Console.WriteLine($"Hasehd password is ====> | {HashedPassword} |");
        //7, return success 
        return Result<UserRegisterResponse>.Success(
         new UserRegisterResponse(
             user.Id,
             user.PhoneNumber,
             user.Role
         )
        );
    }
}