using MediatR;
using ScootyShop.Application.Responses;

namespace ScootyShop.Application.Features.Scooters.Commands.DeleteScooterTable;

public class DeleteScooterCommand : IRequest<BaseCommandResponse>
{
    public Guid Id { get; set; }
  

}

