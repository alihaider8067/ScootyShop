namespace ScootyShop.Application.Features.Scooters.Commands.UpdateScooterTable;

public class UpdateScooterDto
{
    public Guid ScooterId { get; set; }
    public string? Name { get; set; }
    public string? Slug { get; set; }
    public string? ImageUrl { get; set; }
}
