using ScootyShop.Domain.Enums;

namespace ScootyShop.Application.Features.ScooterSpecs.Commands.UpdateScooterSpecs;

public class UpdateScooterSpecsDto
{


    public Guid ScooterId { get; set; }
    public BatteryType BatteryType { get; set; }
    public int BatteryCount { get; set; } = 1;
    public decimal Price { get; set; }
    public int TopSpeedKmh { get; set; }
    public int RangeKm { get; set; }
    public int PowerWatts { get; set; }
    public string? Modes { get; set; }
}
