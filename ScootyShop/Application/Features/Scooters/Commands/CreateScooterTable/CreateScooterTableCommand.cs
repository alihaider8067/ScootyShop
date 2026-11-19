using MediatR;
using ScootyShop.Application.Responses;

namespace ScootyShop.Application.Features.Scooters.Commands.CreateScooterTable;

public class CreateScooterTableCommand : IRequest<BaseCommandResponse>
{
    public CreateScooterDto? ScooterDto { get; set; }
}