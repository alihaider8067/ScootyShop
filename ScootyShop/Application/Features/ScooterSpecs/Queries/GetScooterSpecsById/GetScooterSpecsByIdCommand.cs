using MediatR;

namespace ScootyShop.Application.Features.ScooterSpecs.Queries.GetScooterSpecsById;

public class GetScooterSpecsByIdCommand : IRequest<GetScooterSpecsByIdDto>
{
    public Guid Id { get; set; }

    public GetScooterSpecsByIdDto? dto { get; set; }
}
