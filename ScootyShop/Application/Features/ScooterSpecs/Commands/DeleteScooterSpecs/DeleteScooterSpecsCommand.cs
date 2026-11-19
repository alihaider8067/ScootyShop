using MediatR;
using ScootyShop.Application.Responses;

namespace ScootyShop.Application.Features.ScooterSpecs.Commands.DeleteScooterSpecs;

public class DeleteScooterSpecsCommand : IRequest<BaseCommandResponse>
{
    public Guid Id { get; set; }
}
