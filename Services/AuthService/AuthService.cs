using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using AddisEats.Api.MiniProject.Capston.Configuration;
using AddisEats.Api.MiniProject.Capston.Datas;
using AddisEats.Api.MiniProject.Capston.DTOs.Auth;
using AddisEats.Api.MiniProject.Capston.Models;
using AddisEats.Api.MiniProject.Capston.Results;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;

namespace AddisEats.Api.MiniProject.Capston.Services.AuthService;

public class AuthService : IAuthService
{
    // di inject enadergalen
    private readonly IPasswordHasher<User> _passwordhasher;
    private readonly JwtOptions _jwtOptions;
    public AuthService(IPasswordHasher<User> passwordHasher, IOptions<JwtOptions> jwtOptions)
    {
        _passwordhasher = passwordHasher;
        _jwtOptions = jwtOptions.Value;
    }
    private string GenerateAccessToken(User user)
    {
        // Each piece of information is a claim.
        // In C#, Claim represents one piece of information 
        // ስለዚ claim ክሬት እናደርጋለን
        //? ለምሳሌ ያክል 
        // sub //?ከሆነ => User Id 
        // jti //? => Unique token id 
        // name //? ሚለው ላይ ዋናው መገለጫው በኛ ኬዝ phoneNumber 
        // role //? ሚለው ላይ User Role በተለይ በተልይ ለ Authorization እንጠቀምበታለን

        // JWT  Claim ክሬት እናድርግ፤ ይህም ማለት ከ1 ብላይ ክሌም ስላለ

        var Claims = new List<Claim>() {
            new Claim("sub", user.Id.ToString()),
            new Claim("jti", Guid.NewGuid().ToString()),
            new Claim("name", user.PhoneNumber),
            new Claim("role", user.Role.ToString())
        };

        var key = new SymmetricSecurityKey(
            Encoding.UTF8.GetBytes(_jwtOptions.SecretKey)
        );

        // crate credential by using SigningCredentials የተሰጠውን key ከ algorizm ጋር አድርጎ 

        var credential = new SigningCredentials(
            key,
            SecurityAlgorithms.HmacSha256
        );


        // create actual Jwt object
        //issuer: who created the token — our API.
        // audience: which application/API the token is intended for.
        // claims: the user's identity information.
        // expires: when the token becomes invalid.
        // signingCredentials: how the token is signed.

        var token = new JwtSecurityToken(
            issuer: _jwtOptions.Issuer,
            audience: _jwtOptions.Audience,
            claims: Claims,
            expires: DateTime.UtcNow.AddMinutes(
                _jwtOptions.AccessTokenExpirationMinutes
            ),
            signingCredentials: credential
        );

        // hendler 
        var tokenHandler = new JwtSecurityTokenHandler();

        // በ string ስለሆነ ቶክኑን ምንልከው ግዴታ ወደ string serilization ማድረግ አለብን
        var accessToken = tokenHandler.WriteToken(token);

        return accessToken;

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
            Id = Seed._User.Count == 0 ? 1 : Seed._User.Max(token => token.Id) + 1,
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
        //7, return success 
        return Result<UserRegisterResponse>.Success(
         new UserRegisterResponse(
             user.Id,
             user.PhoneNumber,
             user.Role
         )
        );
    }

    public Result<UserLoginResponse> Login(UserLoginRequest request)
    {
        //1, መጀመሪያ የላከው ስልክ አለ ወይ ካለ ወደ ፓስዎርድ ቼክ ማድረግ ከሌለ ደግሞ ሪጀክት እናደርጋለን

        User? user = Seed._User.FirstOrDefault(user => user.PhoneNumber == request.PhoneNumber);
        //2, user null ከሆነ error message return enadergalen
        if (user is null)
        {
            return Result<UserLoginResponse>.Failure(
                new Error
                {
                    Code = "Auth.InvalidCredentials",
                    Message = "Invalid phone number or password."
                }
            );
        }

        // verifyHashPassword faild or success ymelsal so 

        var verificationResult = _passwordhasher.VerifyHashedPassword
            (
                user,
                user.PasswordHash,
                request.Password
            );
        // check adrgenew faild passwordVerificationResult Failed ከሆነ kehone 
        if (verificationResult == PasswordVerificationResult.Failed)
        {
            return Result<UserLoginResponse>.Failure(
                new Error
                {
                    Code = "Auth.InvalidCredentials",
                    Message = "Invalid phone number or password."
                }
            );
        }

        var accessToken = GenerateAccessToken(user);


        // Generate Secure 64 bit for Refresh token

        var RefToekn64Bytes = RandomNumberGenerator.GetBytes(64);

        // convert to string and serilization
        var refreshToken = Convert.ToBase64String(RefToekn64Bytes);

        // for refresh Toekn expires date useing statndard UTc and 14 day convert
        // ይሄ ማለት በየ14 ቀኑ refresh  yhonal  ወይም በሌላ ቋንቋ expires  yhonal
        var refreshTokenExpiry = DateTime.UtcNow.AddDays(14);

        // refresh token መቀመጥ አለበት ምክንያቱም store አድርገነው ከዛ ቡሀላ ሰርቨር እንዲገለገልበት ማድረግ አለብን ስለዚ
        // ሞዴል ውስጥ አንድ entity create እናደርግለን ማለት ነው

        // ከዛ ቡሃላ አንድ object create አድርገን Seed ላይ ያለው ጊዜያው እንደ database ምንጠቀምበት ላይ እናስቀምጠዋለን


        Seed._RefreshTokens.Add(
            new RefreshToken()
            {
                Id = Seed._RefreshTokens.Count + 1,
                UserId = user.Id,
                Token = refreshToken,
                ExpiresAt = refreshTokenExpiry,
            }
        );


        // return userLoginRestpose using id toekn refreshToken and roles

        UserLoginResponse userResponse = new UserLoginResponse(

        user.Id,
        accessToken,
        refreshToken,
        user.Role
        );

        // Console.WriteLine($"RefreshToken is => {Seed._RefreshTokens[0].Token}");
        return Result<UserLoginResponse>.Success(userResponse);
    }

    public Result<UserLoginResponse> Refresh(string refreshToken)
    {
        // ከ seed ላይ ሪፍሬሽ ቶክኑን ተመሳሳይ ፊልተር እናደርገው እና storedToken እናስቀምጠዋለን
        var storedToken = Seed._RefreshTokens.FirstOrDefault(
            token => token.Token == refreshToken
        );
        // storedToken null ከሆነ invalid refreshtoken return yadergal
        if (storedToken is null)
        {
            return Result<UserLoginResponse>.Failure(
                new Error
                {
                    Code = "Auth.InvalidRefreshToken",
                    Message = "Invalid refresh token."
                }
            );
        }
        // storedToken ሪቮክ ካልተደረገ ወይም ደግሞ ኤክስፓየርዴት ከደረገ አሁንም ኢረር እንመልሳለን
        if (storedToken.RevokedAt is not null ||
        storedToken.ExpiresAt <= DateTime.UtcNow)
        {
            return Result<UserLoginResponse>.Failure(
                new Error
                {
                    Code = "Auth.InvalidRefreshToken",
                    Message = "Invalid refresh token."
                }
            );
        }
        // በተላከን ሪፍሬሽ ቶክን የያዘውን user filter አድርገን user ላይ እናስቀምጠዋለን  ምክንያቱም ሌላ jwt create ለማድረግ same userid እና ሮል ያስፈልገናል
        var user = Seed._User.FirstOrDefault(
        user => user.Id == storedToken.UserId
        );
        // user ፊልተር ስናደርገው null  ከሆነ ወይም ካልተገኘ Error enmelsalen ምክንያቱም user delete የተደረገ Associate yehone refreshtoken
        // ልናገኝ ስለምንችል so
        if (user is null)
        {
            return Result<UserLoginResponse>.Failure(
                new Error
                {
                    Code = "Auth.InvalidRefreshToken",
                    Message = "Invalid refresh token."
                }
            );
        }

        var newRefreshToken = Convert.ToBase64String(
        RandomNumberGenerator.GetBytes(64)
        );

        var newRefreshTokenExpiry = DateTime.UtcNow.AddDays(14);

        //revoked የተደረገውን RevokedAt ላይ ያስቀምጠው እና አዲስ create ያደረግነውን ደግሞ ReplacedByToken ላይ ያስቀምጠዋል
        storedToken.RevokedAt = DateTime.UtcNow;
        storedToken.ReplacedByToken = newRefreshToken;

        // አዲሱን ቶክን seed ላይ ማስቀመጥ አለብን

        Seed._RefreshTokens.Add(
        new RefreshToken
        {
            Id = Seed._RefreshTokens.Count == 0 ? 1 : Seed._RefreshTokens.Max(token => token.Id) + 1,
            UserId = user.Id,
            Token = newRefreshToken,
            ExpiresAt = newRefreshTokenExpiry
        }

        );

        // crate new accessToken and return new user Login Response
        var newAccessToken = GenerateAccessToken(user);

        return Result<UserLoginResponse>.Success(
        new UserLoginResponse(
        user.Id,
        newAccessToken,
        newRefreshToken,
        user.Role
            )
        );

    }


    public Result<bool> Logout(string refreshToken)
    {
        var storedToken = Seed._RefreshTokens.FirstOrDefault(
            token => token.Token == refreshToken
        );

        if (storedToken is null)
        {
            return Result<bool>.Failure(
                new Error
                {
                    Code = "Auth.InvalidRefreshToken",
                    Message = "Invalid refresh token."
                }
            );
        }


        if (storedToken.RevokedAt is not null ||
    storedToken.ExpiresAt <= DateTime.UtcNow)
        {
            return Result<bool>.Failure(
                new Error
                {
                    Code = "Auth.InvalidRefreshToken",
                    Message = "Invalid refresh token."
                }
            );
        }

        storedToken.RevokedAt = DateTime.UtcNow;

        return Result<bool>.Success(true);
    }


}










