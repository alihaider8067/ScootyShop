using System.ComponentModel.DataAnnotations;

namespace ScootyShop.Domain.Enums;

public enum BatteryType
{


    [Display(Name = "Lithium")]
    Lithium = 1,

    [Display(Name = "Graphene")]
    Graphene = 2,

     [Display(Name = "Sodium-ion")]
    
    SodiumIon = 3,

  [Display(Name = "Single Battery (LFP)")]
    SingleBatteryLFP = 4,
 
    [Display(Name = "Dual Battery (LFP)")]
    DualBatteryLFP = 5,

}
