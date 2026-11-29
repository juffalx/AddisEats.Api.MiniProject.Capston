
using System.ComponentModel.DataAnnotations;
using AddisEats.Api.MiniProject.Capston.Validation;

namespace AddisEats.Api.MiniProject.Capston.DTOs;
/// <summary>
///     Represents the data required to create a new customer order.
/// </summary>
public class CreateOrderRequest
{
    /// <summary>
    /// Gets or sets the menu item identifier.
    /// </summary>
    /// <example>1</example>
    [Range(1, int.MaxValue, ErrorMessage = "MenuItemId Should Possitive Number")]
    public int MenuItemId { get; set; }
    /// <summary>
    /// Gets or sets the customer's Ethiopian mobile phone number.
    /// </summary>
    /// <example>0911223344</example>
    [EthiopianMobile]
    public string CustomerPhone { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the restaurant identifier.
    /// </summary>
    /// <example>1</example>
    [Required(ErrorMessage = "RestaurantId is Required!")]
    [Range(1, int.MaxValue, ErrorMessage = "RestaurantId Should Possitive Number")]
    public int RestaurantId { get; set; }

    /// <summary>
    ///  Gets or Sets The Order Delivery Area
    /// </summary>
    /// <example>Bole</example>
    [Required(ErrorMessage = "Area is Required.")]
    [StringLength(50, ErrorMessage = "Area maximum contain 50 characters.")]
    [MinLength(2, ErrorMessage = "Area must contain at least 2 characters.")]
    public string Area { get; set; } = string.Empty;

    /// <summary>
    ///  Gets or Sets The Order Quantity
    /// </summary>
    /// <example>14</example>
    [Range(1, 50, ErrorMessage = "Quantity should between 1 and 50")]
    public int Qty { get; set; }

}