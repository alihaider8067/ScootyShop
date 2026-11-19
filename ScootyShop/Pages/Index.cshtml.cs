using MediatR;
using Microsoft.AspNetCore.Mvc.RazorPages;
using ScootyShop.Application.Features.Scooters.Queries.GetScooterTableByList;
using ScootyShop.Application.Features.ScooterSpecs.Queries.GetScooterSpecsByList;

namespace ScootyShop.Pages
{
    public class IndexModel : PageModel
    {
        private readonly IMediator _mediator;

        public List<GetScooterByListDto> Scooters { get; set; } = new();

       
        public List<GetScooterByListDto> CompareScooters { get; set; } = new();

      
        public List<GetScooterSpecsByListDto> AllSpecs { get; set; } = new();

        public IndexModel(IMediator mediator)
        {
            _mediator = mediator;
        }

        public async Task OnGetAsync()
        {
           
            Scooters = await _mediator.Send(
                new GetScooterCommandByList()
            );

            
        }
    }
}