
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using ScootyShop.Application.Features.Scooters.Queries.GetScooterTableByList;
using ScootyShop.Application.Features.ScooterSpecs.Commands.CreateScooterSpecs;
using ScootyShop.Application.Features.ScooterSpecs.Commands.DeleteScooterSpecs;
using ScootyShop.Application.Features.ScooterSpecs.Commands.UpdateScooterSpecs;
using ScootyShop.Application.Features.ScooterSpecs.Queries.GetScooterSpecsByList;
using ScootyShop.Domain.Entities;
using ScootyShop.Domain.Enums;
using ScootyShop.Pages.Models;
using System.ComponentModel.DataAnnotations;
using System.Reflection;

namespace ScootyShop.Pages.Admin.Specs;

public class IndexModel : PageModel
{
    private readonly IMediator _mediator;

    public IndexModel(IMediator mediator)
    {
        _mediator = mediator;
    }

 
    [BindProperty(SupportsGet = true)]
    public Guid? ScooterId { get; set; }

    [BindProperty]
    public CreateScooterSpecsDto Spec { get; set; } = new();

    
    public List<SelectListItem> Scooters { get; set; } = new();

    public List<SelectListItem> BatteryTypes { get; set; } = new();

   
    public List<GetScooterSpecsByListDto> Rows { get; set; } = new();

    public string? SelectedScooterName { get; set; }

    [TempData]
    public string? SuccessMessage { get; set; }


    // GET
    public async Task OnGetAsync()
    {
        await LoadAsync();
    }


    // EDIT
    public async Task<IActionResult> OnGetEditAsync(Guid id, Guid scooterId)
    {
        ScooterId = scooterId;

        ModelState.Clear();

        var allRows = await _mediator.Send(
            new GetScooterSpecsByListCommand());

        var spec = allRows.FirstOrDefault(x => x.Id == id);

        if (spec == null)
            return NotFound();

        Spec = new CreateScooterSpecsDto
        {
            Id = spec.Id,
            
            BatteryType = spec.BatteryType,
            Price = spec.Price,
            TopSpeedKmh = spec.TopSpeedKmh,
            RangeKm = spec.RangeKm,
            PowerWatts = spec.PowerWatts,
            Modes = spec.Modes
        };

        await LoadAsync();

        return Page();
    }


    // ADD + UPDATE
    public async Task<IActionResult> OnPostAsync()
    {
        if (ScooterId == null || ScooterId == Guid.Empty)
        {
            ModelState.AddModelError(
                "ScooterId",
                "Please select a scooter.");
        }

        if (!ModelState.IsValid)
        {
            await LoadAsync();
            return Page();
        }

        bool success;
        string? message;

        if (Spec.Id != Guid.Empty)
        {
        

            var response = await _mediator.Send(
                new UpdateScooterSpecsCommand
                {
                    Id = Spec.Id,

                    UpdateScooterSpecsDto = new UpdateScooterSpecsDto
                    {
                        ScooterId = ScooterId!.Value,

                        BatteryType = Spec.BatteryType,
                        Price = Spec.Price,

                        TopSpeedKmh = Spec.TopSpeedKmh,
                        RangeKm = Spec.RangeKm,
                        PowerWatts = Spec.PowerWatts,
                        Modes = Spec.Modes
                    }
                });

            success = response.Success;

            message = response.Message ??
                (success ? "Spec updated successfully." : "Update failed.");
        }
        else
        {
            // CREATE

            var response = await _mediator.Send(
                new CreateScooterSpecsCommand
                {
                    Spec = new CreateScooterSpecsDto
                    {
                        ScooterId = ScooterId!.Value,

                        BatteryType = Spec.BatteryType,
                        Price = Spec.Price,

                        TopSpeedKmh = Spec.TopSpeedKmh,
                        RangeKm = Spec.RangeKm,
                        PowerWatts = Spec.PowerWatts,
                        Modes = Spec.Modes
                    }
                });

            success = response.Success;

            message = response.Message ??
                (success ? "Spec added successfully." : "Save failed.");
        }

        if (success)
        {
            SuccessMessage = message;

            return RedirectToPage(new
            {
                scooterId = ScooterId
            });
        }

        ModelState.Clear();

        ModelState.AddModelError("", message!);

        await LoadAsync();

        return Page();
    }


    // DELETE
    public async Task<IActionResult> OnPostDeleteAsync(Guid id, Guid? scooterId)
    {
        ScooterId = scooterId;

        var response = await _mediator.Send(
            new DeleteScooterSpecsCommand
            {
                Id = id
            });

        if (response.Success)
        {
            SuccessMessage = response.Message ??
                "Spec deleted successfully.";

            return RedirectToPage(new
            {
                scooterId = ScooterId
            });
        }

        ModelState.AddModelError(
            "",
            response.Message ?? "Delete failed.");

        Spec = new CreateScooterSpecsDto();

        await LoadAsync();

        return Page();
    }



    private async Task LoadAsync()
    {
     

        var scooters = await _mediator.Send(
            new GetScooterCommandByList());

        Scooters = new List<SelectListItem>
        {
            new SelectListItem
            {
                Text = "-- Select Scooter --",
                Value = ""
            }
        };

        Scooters.AddRange(
            scooters.Select(x => new SelectListItem
            {
                Text = x.Name,
                Value = x.Id.ToString()
            }));

        SelectedScooterName = ScooterId.HasValue
            ? scooters.FirstOrDefault(x => x.Id == ScooterId.Value)?.Name
            : null;



        BatteryTypes = Enum.GetValues<BatteryType>()
            .Select(x => new SelectListItem
            {
                Value = ((int)x).ToString(),

                Text = typeof(BatteryType)
                    .GetMember(x.ToString())
                    .First()
                    .GetCustomAttribute<DisplayAttribute>()?
                    .GetName() ?? x.ToString()
            })
            .ToList();


      

        var allRows = await _mediator.Send(
            new GetScooterSpecsByListCommand());

        Rows = ScooterId.HasValue
            ? allRows
                .Where(x => x.ScooterId == ScooterId.Value)
                .ToList()
            : new List<GetScooterSpecsByListDto>();
    }
}
