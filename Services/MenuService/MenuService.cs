using AddisEats.Api.MiniProject.Capston.Datas;
using AddisEats.Api.MiniProject.Capston.DTOs;
using AddisEats.Models;

namespace AddisEats.Api.MiniProject.Capston.Services.MenuService;


public class MenuService : IMenuService
{
    public MenuItem Create(CreateMenuItemRequest request)
    {
        var nextId = Seed._MenuItems.Count == 0
            ? 1
            : Seed._MenuItems.Max(m => m.Id) + 1;

        var item = new MenuItem
        {
            Id = nextId,
            Name = request.Name.Trim(),
            Category = request.Category.Trim(),
            Price = request.Price
        };

        Seed._MenuItems.Add(item);
        return item;
    }
}