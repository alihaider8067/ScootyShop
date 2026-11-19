namespace ScootyShop.Application.Features.ScooterSpecs.Queries.GetScooterSpecsById;

public class GetScooterSpecsByIdDto 
{
    

    public Guid ScooterId { get; set; }
    public string? BatteryType { get; set; }
    public decimal Price { get; set; }
    public int TopSpeedKmh { get; set; }
    public int RangeKm { get; set; }
    public int PowerWatts { get; set; }
    public string? Modes { get; set; }
}
