using MediatR;
using ScootyShop.Application.Contracts.Persistence;

namespace ScootyShop.Application.Features.ScooterSpecs.Queries.GetScooterSpecsById;

public class GetScooterSpecsByIdCommandHandler : IRequestHandler<GetScooterSpecsByIdCommand, GetScooterSpecsByIdDto>
{
    private readonly IScooterSpecRepository _scooterSpecsRepository;

    public GetScooterSpecsByIdCommandHandler(IScooterSpecRepository scooterSpecsRepository)
    {
        _scooterSpecsRepository = scooterSpecsRepository;
    }

    public async Task<GetScooterSpecsByIdDto> Handle(GetScooterSpecsByIdCommand request, CancellationToken cancellationToken)
    {  
        var scooterSpecs = await _scooterSpecsRepository.GetScooterSpecByIdAsync(request.Id);
        if(scooterSpecs is null)
        {
            return null;
        }
        else
        {
            var dto = new GetScooterSpecsByIdDto
            {

               
                ScooterId = scooterSpecs.ScooterId,
                BatteryType = scooterSpecs.BatteryType.ToString(),
                Price = scooterSpecs.Price,
                TopSpeedKmh = scooterSpecs.TopSpeedKmh,
                RangeKm = scooterSpecs.RangeKm,
                PowerWatts = scooterSpecs.PowerWatts,
                Modes = scooterSpecs.Modes,

            };
            return dto;
        }
    }
}
