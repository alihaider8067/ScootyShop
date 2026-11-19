using ScootyShop.Domain.Enums;
using System.ComponentModel.DataAnnotations;

namespace ScootyShop.Pages.Models;

public class ScooterSpecFormModel
{
    public Guid Id { get; set; }

  
    public BatteryType BatteryType { get;  set; }
   
    public decimal Price { get;  set; }
    public int TopSpeedKmh { get; set; }


    public int RangeKm { get; set; }

  
    public int PowerWatts { get; set; }

    public string? Modes { get; set; }
}
