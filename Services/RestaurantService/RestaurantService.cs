using AddisEats.Api.MiniProject.Capston.Datas;
using AddisEats.Api.MiniProject.Capston.Models;

namespace AddisEats.Api.MiniProject.Capston.Services.RestaurantService;

public class RestaurantService : IRestaurantService
{
    private readonly List<Restaurant> _allDish = Seed.Restaurants;
    public List<Restaurant> Search(RestaurantQuery r)
    {
        int page = Math.Max(1, r.Page);
        int limit = Math.Clamp(r.Limit, 1, 100);

        var result = _allDish
            .Where(item => r.Area.Count == 0 || r.Area.Contains(item.Area))
            .Skip((page - 1) * limit)
            .Take(limit)
            .ToList();

        return result;
    }
    public Restaurant GetById(int id)
    {
        Restaurant? result = _allDish.Where(r => r.Id == id).FirstOrDefault();

        return result;
    }
}