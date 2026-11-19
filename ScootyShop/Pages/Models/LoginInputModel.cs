using System.ComponentModel.DataAnnotations;

using System.ComponentModel.DataAnnotations;
namespace ScootyShop.Pages.Models;

public class LoginInputModel
{





    [Required]
    [EmailAddress]
    public string Email { get; set; } = string.Empty;

    [Required]
    public string Password { get; set; } = string.Empty;

}
