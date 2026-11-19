using ScootyShop.Domain.Enums;

namespace ScootyShop.Domain.Entities;

public class ScooterSpec
{
    public Guid Id { get; set; }

    public Guid ScooterId { get; set; }
    public ScooterTable? Scooter { get; set; }

    
    public BatteryType BatteryType { get; set; }
    public decimal Price { get; set; }

    public int TopSpeedKmh { get; set; }
    public int RangeKm { get; set; }
    public int PowerWatts { get; set; }
    public string? Modes { get; set; }
}