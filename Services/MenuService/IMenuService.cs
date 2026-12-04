using AddisEats.Api.MiniProject.Capston.DTOs;
using AddisEats.Models;

public interface IMenuService
{
    public MenuItem Create(CreateMenuItemRequest request);
}