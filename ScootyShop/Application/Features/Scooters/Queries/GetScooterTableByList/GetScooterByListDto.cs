namespace ScootyShop.Application.Features.Scooters.Queries.GetScooterTableByList;

public class GetScooterByListDto
{
    public Guid Id { get; set; }
    public string Name { get; set; }
    public string? ImageUrl { get; set; }

    public string? Slug { get; set; }
}
