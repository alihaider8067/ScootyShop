
namespace ScootyShop.Pages.Models;

public class CreateScooterInputModel
{
    public Guid Id { get; set; }
    public string? Name { get; set; } 
    public string? Slug { get; set; } 
    public string? ImageUrl { get; set; }
    public IFormFile? ImageFile { get; set; }

  
}
