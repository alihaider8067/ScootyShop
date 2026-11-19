

namespace ScootyShop.Domain.Entities;

public class ScooterTable
{
    public Guid Id { get; set; }
    public string? Name { get; set; }
    public string? Slug { get; set; }
    public string? ImageUrl { get; set; }

    public List<ScooterSpec> Specs { get; set; } = [];


}
