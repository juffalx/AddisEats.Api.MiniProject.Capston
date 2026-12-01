using AddisEats.Api.MiniProject.Capston.Validation;
namespace AddisEats.Api.MiniProject.Capston.Models;

public class User
{
    public int Id{get; set;}
    [EthiopianMobile]
    public string PhoneNumber { get; set; } = string.Empty;

    public string PasswordHash { get; set; } = string.Empty;

    public UserRole Role { get; set; } = UserRole.Customer;
    

}


// Add a User entity with an Ethiopian mobile number, a password hash 
// and a role. Seed a customer, a restaurant and a courier.