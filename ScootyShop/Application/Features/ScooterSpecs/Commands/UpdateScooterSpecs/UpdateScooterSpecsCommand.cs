using MediatR;
using ScootyShop.Application.Responses;

namespace ScootyShop.Application.Features.ScooterSpecs.Commands.UpdateScooterSpecs;

public class UpdateScooterSpecsCommand : IRequest<BaseCommandResponse>
{
    public Guid Id { get; set; }

    public UpdateScooterSpecsDto? UpdateScooterSpecsDto { get; set; }
}
