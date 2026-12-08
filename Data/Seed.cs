using AddisEats.Api.MiniProject.Capston.Models;
using AddisEats.Models;
using Microsoft.AspNetCore.Identity;

namespace AddisEats.Api.MiniProject.Capston.Datas;

public static class Seed
{

    static Seed()
    {
        var hasher = new PasswordHasher<User>();

        var restaurantUser = _User.First(u => u.Id == 2);
        restaurantUser.PasswordHash =
            hasher.HashPassword(restaurantUser, "123");

        var customerUser = _User.First(u => u.Id == 1);
        customerUser.PasswordHash =
            hasher.HashPassword(customerUser, "123");
    }
    public static List<Restaurant> Restaurants = new List<Restaurant>
{
    // Bole — 5 restaurants
    new()
    {
        Id = 1,
        Name = "Kategna Restaurant",
        Area = "Bole",
        DeliveryFeeEtb = 150m,
        IsActive = true,
        OwnerPhone = "0910101010",
        CommissionRate = 0.10m
    },
    new()
    {
        Id = 2,
        Name = "Golden Plate Restaurant",
        Area = "Bole",
        DeliveryFeeEtb = 180m,
        IsActive = true,
        OwnerPhone = "0910111213",
        CommissionRate = 0.12m
    },
    new()
    {
        Id = 3,
        Name = "Go Fresh Meals",
        Area = "Bole",
        DeliveryFeeEtb = 200m,
        IsActive = true,
        OwnerPhone = "0911001003",
        CommissionRate = 0.10m
    },
    new()
    {
        Id = 4,
        Name = "HOTTO",
        Area = "Bole",
        DeliveryFeeEtb = 220m,
        IsActive = true,
        OwnerPhone = "0911001004",
        CommissionRate = 0.15m
    },
    new()
    {
        Id = 5,
        Name = "2000 Habesha Cultural Restaurant",
        Area = "Bole",
        DeliveryFeeEtb = 170m,
        IsActive = true,
        OwnerPhone = "0911001005",
        CommissionRate = 0.12m
    },

    // Kazanchis — 3 restaurants
    new()
    {
        Id = 6,
        Name = "Henom Restaurant",
        Area = "Kazanchis",
        DeliveryFeeEtb = 250m,
        IsActive = true,
        OwnerPhone = "0911001006",
        CommissionRate = 0.10m
    },
    new()
    {
        Id = 7,
        Name = "Sichuan Chinese Restaurant",
        Area = "Kazanchis",
        DeliveryFeeEtb = 230m,
        IsActive = true,
        OwnerPhone = "0911001007",
        CommissionRate = 0.15m
    },
    new()
    {
        Id = 8,
        Name = "Belvedere Restaurant",
        Area = "Kazanchis",
        DeliveryFeeEtb = 210m,
        IsActive = true,
        OwnerPhone = "0911001008",
        CommissionRate = 0.12m
    },

    // Piassa — 2 restaurants
    new()
    {
        Id = 9,
        Name = "Keteme Restaurant",
        Area = "Piassa",
        DeliveryFeeEtb = 280m,
        IsActive = true,
        OwnerPhone = "0911001009",
        CommissionRate = 0.10m
    },
    new()
    {
        Id = 10,
        Name = "Tea Room Pastry and Restaurant",
        Area = "Piassa",
        DeliveryFeeEtb = 250m,
        IsActive = true,
        OwnerPhone = "0911001010",
        CommissionRate = 0.12m
    },

    // Sarbet — 2 restaurants
    new()
    {
        Id = 11,
        Name = "Temsalet Kitchen",
        Area = "Sarbet",
        DeliveryFeeEtb = 300m,
        IsActive = true,
        OwnerPhone = "0911001011",
        CommissionRate = 0.15m
    },
    new()
    {
        Id = 12,
        Name = "Delmela Sarbet",
        Area = "Sarbet",
        DeliveryFeeEtb = 270m,
        IsActive = true,
        OwnerPhone = "0911001012",
        CommissionRate = 0.10m
    }
};


    public static List<MenuItem> _MenuItems = new List<MenuItem>()
    {
        new MenuItem(){Id=1,Name="FIRFIR", Category="Main", Price=150,RestaurantId=1},
        new MenuItem(){Id=2,Name="Chechebsa", Category="Fast", Price=180,RestaurantId=2},
        new MenuItem(){Id=3,Name="Genfo", Category="Slow", Price=120,RestaurantId=3},
        new MenuItem(){Id=4,Name="Dulet", Category="Main", Price=250,RestaurantId=1},
        new MenuItem(){Id=5,Name="Gomen", Category="Fast", Price=160,RestaurantId=2},
        new MenuItem(){Id=6,Name="Misir", Category="Slow", Price=140,RestaurantId=4},
        new MenuItem(){Id=7,Name="Beyaynet", Category="Main", Price=220,RestaurantId=5},
        new MenuItem(){Id=8,Name="Enkulal", Category="Fast", Price=130,RestaurantId=6},
        new MenuItem(){Id=9,Name="Ful", Category="Slow", Price=170,RestaurantId=7},
        new MenuItem(){Id=10,Name="Kikil", Category="Main", Price=280,RestaurantId=2},
        new MenuItem(){Id=11,Name="Azifa", Category="Fast", Price=110,RestaurantId=1},
        new MenuItem(){Id=12,Name="Shinbra", Category="Slow", Price=190,RestaurantId=2},
        new MenuItem(){Id=13,Name="Quanta Firfir", Category="Main", Price=320,RestaurantId=1},
        new MenuItem(){Id=14,Name="Bula", Category="Fast", Price=200,RestaurantId=8},
        new MenuItem(){Id=15,Name="Kurt", Category="Slow", Price=350,RestaurantId=7},


    };

    public static List<User> _User = new List<User>()
{
       new User()
    {
        Id = 1,
        Role = UserRole.Customer,
        PhoneNumber = "0911121314",
        PasswordHash = "",
        Name = "Almaz <script>alert(1)</script> Bekele",
        Email = "almaz@example.com"
    },
    new User()
    {
        Id = 2,
        Role = UserRole.Restaurant,
        PhoneNumber = "0910111213",
        PasswordHash = "",
        Name = "Nati <script>alert(2)</script> Bekele",
        Email = "nati@example.com"
    },
    new User()
    {
        Id = 3,
        Role = UserRole.Courier,
        PhoneNumber = "0710203040",
        PasswordHash = "",
        Name = "Mame <script>alert(3)</script> Bekele",
        Email = "mme@example.com"
    }
};


    public static List<RefreshToken> _RefreshTokens = new();
}