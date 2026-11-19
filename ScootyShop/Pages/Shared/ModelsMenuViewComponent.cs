using MediatR;
using Microsoft.AspNetCore.Mvc;
using ScootyShop.Application.Features.Scooters.Queries.GetScooterTableByList;

namespace ScootyShop.ViewComponents;

public class ModelsMenuViewComponent : ViewComponent
{
    private readonly IMediator _mediator;

    public ModelsMenuViewComponent(IMediator mediator)
    {
        _mediator = mediator;
    }

    public async Task<IViewComponentResult> InvokeAsync()
    {
        var all = await _mediator.Send(new GetScooterCommandByList());

        var items = all
            .OrderBy(x => x.Name)
            .Select(x => new MegaMenuItem
            {
                Id = x.Id,
                Name = x.Name,
                Slug = x.Slug,
                ImageUrl = x.ImageUrl
            })
            .ToList();

        return View(items);
    }
}

public class MegaMenuItem
{
    public Guid Id { get; set; }
    public string? Name { get; set; }
    public string? Slug { get; set; }
    public string? ImageUrl { get; set; }
}