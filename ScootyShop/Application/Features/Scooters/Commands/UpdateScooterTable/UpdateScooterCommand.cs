using MediatR;
using ScootyShop.Application.Responses;

namespace ScootyShop.Application.Features.Scooters.Commands.UpdateScooterTable;

public class UpdateScooterCommand : IRequest<BaseCommandResponse>
{
    public Guid Id { get; set; } 
  public UpdateScooterDto? UpdateScooterDto { get; set; }
}
