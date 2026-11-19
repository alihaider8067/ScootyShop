
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Razor.Internal;
using Microsoft.AspNetCore.Mvc.RazorPages;
using ScootyShop.Application.Features.Scooters.Queries.GetScooterTableByList;
using ScootyShop.Application.Features.ScooterSpecs.Queries.GetScooterSpecsByList;
using ScootyShop.Domain.Enums;
using System.ComponentModel.DataAnnotations;
using System.Reflection;

namespace ScootyShop.Pages;

public class DetailModel : PageModel
{
    private readonly IMediator _mediator;

    public DetailModel(IMediator mediator)
    {
        _mediator = mediator;
    }

    [BindProperty(SupportsGet = true)]
    public Guid ScooterId { get; set; }
    [BindProperty(SupportsGet = true)]
    public string? Slug { get; set; }
    public GetScooterByListDto? Scooter { get; set; }

    public List<GetScooterSpecsByListDto> Specs { get; set; } = new();

    public async Task<IActionResult> OnGetAsync()
    {
       
        var scooters = await _mediator.Send(
            new GetScooterCommandByList()
        );

        
        Scooter = scooters.FirstOrDefault(x => x.Id == ScooterId);

        if (Scooter == null)
            return NotFound();

      
        var allSpecs = await _mediator.Send(
            new GetScooterSpecsByListCommand()
        );

   
        Specs = allSpecs
            .Where(x => x.ScooterId == ScooterId)
            .ToList();

        return Page();
    }
    public string GetBatteryTypeName(BatteryType batteryType)
    {
        if (!Enum.IsDefined(typeof(BatteryType), batteryType))
            return "Standard";

        var member = typeof(BatteryType).GetMember(batteryType.ToString()).FirstOrDefault();

        return member?.GetCustomAttribute<DisplayAttribute>()?.GetName()
               ?? batteryType.ToString();
    }

}
