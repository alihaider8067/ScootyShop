using MediatR;
using ScootyShop.Application.Contracts.Persistence;
using ScootyShop.Application.Responses;

namespace ScootyShop.Application.Features.ScooterSpecs.Commands.DeleteScooterSpecs;

public class DeleteScooterSpecsCommandHandler : IRequestHandler<DeleteScooterSpecsCommand, BaseCommandResponse>
{
    private readonly IScooterSpecRepository _scooterSpecsRepository;

    public DeleteScooterSpecsCommandHandler(IScooterSpecRepository scooterSpecRepository)
    {
        _scooterSpecsRepository = scooterSpecRepository;
    }
    public async Task<BaseCommandResponse> Handle(DeleteScooterSpecsCommand request, CancellationToken cancellationToken)
    {
        var scooterSpecsToDelete = await _scooterSpecsRepository.GetScooterSpecByIdAsync(request.Id);
        if (scooterSpecsToDelete == null)
        {
            throw new InvalidOperationException("Scooter specification not found.");
        }

        await _scooterSpecsRepository.DeleteScooterSpecAsync(scooterSpecsToDelete);
        return new BaseCommandResponse {
            Success = true,
            Message = "Scooter specification deleted successfully." };
    }
}
