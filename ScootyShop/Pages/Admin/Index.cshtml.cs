using MediatR;
using Microsoft.AspNetCore.Mvc.RazorPages;
using ScootyShop.Application.Features.Scooters.Queries.GetScooterTableByList;

namespace ScootyShop.Pages.Admin;

public class IndexModel : PageModel
{
    private readonly IMediator _mediator;

    public IndexModel(IMediator mediator)
    {
        _mediator = mediator;
    }

    public List<GetScooterByListDto> Scooters { get; set; } = new();

    public async Task OnGetAsync()
    {
        Scooters = await _mediator.Send(
            new GetScooterCommandByList()
        );
    }
}