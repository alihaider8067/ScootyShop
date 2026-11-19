using MediatR;
using ScootyShop.Application.Contracts.Persistence;
using ScootyShop.Application.Responses;
using ScootyShop.Persistence.Repositories;

namespace ScootyShop.Application.Features.ScooterSpecs.Commands.UpdateScooterSpecs;

public class UpdateScooterSpecsCommandHandler : IRequestHandler<UpdateScooterSpecsCommand, BaseCommandResponse>
{
    private readonly IScooterSpecRepository _scooterSpecRepository;
    private readonly IScooterTableRepository _scooterTableRepository;
    public UpdateScooterSpecsCommandHandler(IScooterSpecRepository scooterSpecRepository, IScooterTableRepository scooterTableRepository)
    {
        _scooterSpecRepository = scooterSpecRepository;
        _scooterTableRepository = scooterTableRepository;
    }
    public async Task<BaseCommandResponse> Handle(UpdateScooterSpecsCommand request, CancellationToken cancellationToken)
    {
        var response = new BaseCommandResponse();
        var dto = request.UpdateScooterSpecsDto;
        if (dto == null)
        {
            response.Success = false;
            response.Message = "Invalid request data.";
            return response;
        }
        var scooterSpecToUpdate = await _scooterSpecRepository.GetScooterSpecByIdAsync(request.Id);
        if(scooterSpecToUpdate == null)
        {
            response.Success = false;
            response.Message = $"Scooter spec with ID {request.Id} not found.";
            return response;
        }
        var scooter = await _scooterTableRepository.GetScooterTableByIdAsync(dto.ScooterId);
        if (scooter == null)
        {
            response.Success = false;
            response.Message = "Scooter not found.";
            return response;
        }
        var duplicate = await _scooterSpecRepository
          .GetScooterSpecByScooterAndBatteryAsync(dto.ScooterId, dto.BatteryType);

        if (duplicate != null && duplicate.Id != request.Id)
        {
            response.Success = false;
            response.Message = "Specifications for this scooter and battery type already exist.";
            return response;
        }
        else
        {
            scooterSpecToUpdate.ScooterId = request.UpdateScooterSpecsDto.ScooterId;
            scooterSpecToUpdate.BatteryType = request.UpdateScooterSpecsDto.BatteryType;
            scooterSpecToUpdate.Price = request.UpdateScooterSpecsDto.Price;
            scooterSpecToUpdate.TopSpeedKmh = request.UpdateScooterSpecsDto.TopSpeedKmh;
            scooterSpecToUpdate.RangeKm = request.UpdateScooterSpecsDto.RangeKm;
            scooterSpecToUpdate.PowerWatts = request.UpdateScooterSpecsDto.PowerWatts;
            scooterSpecToUpdate.Modes = request.UpdateScooterSpecsDto.Modes;
            var result = await _scooterSpecRepository.UpdateScooterSpecAsync(scooterSpecToUpdate);
            response.Success = result;
            response.Message = result ? "Scooter spec updated successfully." : "Failed to update scooter spec.";
            return response;
        }
    }
}
