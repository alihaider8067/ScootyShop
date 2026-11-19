using MediatR;

namespace ScootyShop.Application.Features.Scooters.Queries.GetScooterTableById;

public class GetScooterCommandById : IRequest<GetScooterByIdDto>
{
    public Guid ScooterId { get; set; }
}
