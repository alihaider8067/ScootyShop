using ScootyShop.Domain.Enums;

namespace ScootyShop.Application.Features.ScooterSpecs.Commands.CreateScooterSpecs;

public class CreateScooterSpecsDto
{
   
    public Guid Id { get; set; }
    public Guid ScooterId { get; set; }
    public BatteryType BatteryType { get; set; }
    public decimal Price { get; set; }
    public int TopSpeedKmh { get; set; }
    public int RangeKm { get; set; }
    public int PowerWatts { get; set; }
    public string? Modes { get; set; }
}
