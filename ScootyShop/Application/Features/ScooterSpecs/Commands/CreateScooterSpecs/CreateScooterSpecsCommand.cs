using MediatR;
using ScootyShop.Application.Responses;

namespace ScootyShop.Application.Features.ScooterSpecs.Commands.CreateScooterSpecs;

public class CreateScooterSpecsCommand : IRequest<BaseCommandResponse>
{
    public CreateScooterSpecsDto? CreateScooterSpecsDto { get; set; }
}
