using MediatR;
using ScootyShop.Application.Contracts.Persistence;

namespace ScootyShop.Application.Features.ScooterSpecs.Queries.GetScooterSpecsByList;

public class GetScooterSpecsByListCommandHandler : IRequestHandler<GetScooterSpecsByListCommand, List<GetScooterSpecsByListDto>>
{

   private readonly IScooterSpecRepository _scooterSpecRepository;

    public GetScooterSpecsByListCommandHandler(IScooterSpecRepository scooterSpecRepository)
    {
        _scooterSpecRepository = scooterSpecRepository;
    }
    public async Task<List<GetScooterSpecsByListDto>> Handle(GetScooterSpecsByListCommand request, CancellationToken cancellationToken)
    {
       var scooterSpecs = await _scooterSpecRepository.GetAllScooterSpecsAsync();
       var dtoList = scooterSpecs.Select(s => new GetScooterSpecsByListDto
        {
            Id = s.Id,
            ScooterId = s.ScooterId,
            BatteryType = s.BatteryType,
            Price = s.Price,
            TopSpeedKmh = s.TopSpeedKmh,
            RangeKm=s.RangeKm,
            PowerWatts = s.PowerWatts,
            Modes = s.Modes,
        }).ToList();

       return dtoList;


    }
}
