using MediatR;
using ScootyShop.Application.Contracts.Persistence;
using ScootyShop.Application.Responses;

namespace ScootyShop.Application.Features.ScooterSpecs.Commands.CreateScooterSpecs;

public class CreateScooterSpecsCommandHandler : IRequestHandler<CreateScooterSpecsCommand, BaseCommandResponse>
{
    private readonly IScooterSpecRepository _scooterSpecsRepository;
    private readonly IScooterTableRepository _scooterTableRepository;

    public CreateScooterSpecsCommandHandler(IScooterSpecRepository scooterSpecsRepository, IScooterTableRepository scooterTableRepository)
    {
        _scooterSpecsRepository = scooterSpecsRepository;
        _scooterTableRepository = scooterTableRepository;
    }
    public async Task<BaseCommandResponse> Handle(CreateScooterSpecsCommand request, CancellationToken cancellationToken)
    {
        var response = new BaseCommandResponse();
        var dto = request.CreateScooterSpecsDto;

        if (dto == null)
        {
            response.Success = false;
            response.Message = "Invalid request data.";
            return response;
        }

        var scooter = await _scooterTableRepository.GetScooterTableByIdAsync(dto.ScooterId);
        if (scooter == null)
        {
            response.Success = false;
            response.Message = "Scooter not found.";
            return response;
        }


        var existingSpecs = await _scooterSpecsRepository
        .GetScooterSpecByScooterAndBatteryAsync(dto.ScooterId, dto.BatteryType);

        if (existingSpecs != null)
        {
            response.Success = false;
            response.Message = "Specifications for this scooter and battery type already exist.";
            return response;
        }

        var scooterSpecs = new ScootyShop.Domain.Entities.ScooterSpec
        {
            Id = Guid.NewGuid(),
            ScooterId = dto.ScooterId,
            BatteryType = dto.BatteryType,
            Price = dto.Price,
            TopSpeedKmh = dto.TopSpeedKmh,
            RangeKm = dto.RangeKm,
            PowerWatts = dto.PowerWatts,
            Modes = dto.Modes?.Trim()
        };

        await _scooterSpecsRepository.AddScooterSpecAsync(scooterSpecs);   

        response.Success = true;
        response.Message = "Scooter specification created successfully.";
        return response;
    }
}
