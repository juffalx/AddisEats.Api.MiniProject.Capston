using AddisEats.Api.MiniProject.Capston.Datas;
using AddisEats.Models;

namespace AddisEats.Api.MiniProject.Capston.DTOs;

public record CreateMenuItemRequest(string Name, string Category, decimal Price);

