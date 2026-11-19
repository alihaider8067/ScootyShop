using MediatR;

namespace ScootyShop.Application.Features.ScooterSpecs.Queries.GetScooterSpecsByList;

public class GetScooterSpecsByListCommand : IRequest<List<GetScooterSpecsByListDto>>
{
    public Guid Id { get; set; }
}
