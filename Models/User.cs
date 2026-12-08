using AddisEats.Api.MiniProject.Capston.Validation;
namespace AddisEats.Api.MiniProject.Capston.Models;

public class User
{
    public int Id { get; set; }
    public string PhoneNumber { get; set; } = string.Empty;

    public string PasswordHash { get; set; } = string.Empty;

    public UserRole Role { get; set; } = UserRole.Customer;
    public string Name { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;

}


// Add a User entity with an Ethiopian mobile number, a password hash 
// and a role. Seed a customer, a restaurant and a courier.