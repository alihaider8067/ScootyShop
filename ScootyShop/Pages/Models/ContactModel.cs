

using System.ComponentModel.DataAnnotations;

namespace ScootyShop.Pages.Models;

public class ContactModel
{
    public Guid Id { get; set; }

    [Required]
    public string Name { get; set; }
    [Required]
    public string PhoneNum { get; set; }
    [Required]
    public string Email { get; set; }
    [Required]
    public string Address { get; set; }
    [Required]
    public string City { get; set; }
}
