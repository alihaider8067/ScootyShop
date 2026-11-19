using MediatR;
using ScootyShop.Application.Contracts.Persistence;
using ScootyShop.Application.Responses;
using ScootyShop.Domain.Entities;

namespace ScootyShop.Application.Features.Scooters.Commands.DeleteScooterTable;

public class DeleteScooterCommandHandler : IRequestHandler<DeleteScooterCommand, BaseCommandResponse>
{
    private readonly IScooterTableRepository _scooterTableRepository;
    public DeleteScooterCommandHandler(IScooterTableRepository scooterTableRepository)
    {
        _scooterTableRepository = scooterTableRepository;
    }
    public async Task<BaseCommandResponse> Handle(DeleteScooterCommand request, CancellationToken cancellationToken)
    {
        var scooterToDelete = await _scooterTableRepository.GetScooterTableByIdAsync(request.Id);

        if (scooterToDelete == null)
            return new BaseCommandResponse { Success = false, Message = "Scooter not found." };

        var result = await _scooterTableRepository.DeleteScooterTableAsync(request.Id);
        return new BaseCommandResponse { Success = true, Message = "Scooter deleted." };
    }
}
