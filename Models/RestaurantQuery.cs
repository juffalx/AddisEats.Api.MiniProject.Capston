using System.ComponentModel.DataAnnotations;

namespace AddisEats.Api.MiniProject.Capston.Models;

public class RestaurantQuery
{
    [MaxLength(20)]
    public List<string> Area { get; set; } = new();

    public decimal MaxFeeEtb { get; set; }
    public int Page { get; set; }
    public int Limit { get; set; }
}