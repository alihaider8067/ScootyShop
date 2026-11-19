using MediatR;
using ScootyShop.Application.Contracts.Persistence;

namespace ScootyShop.Application.Features.Scooters.Queries.GetScooterTableByList;

public class GetScooterCommandHandlerByList : IRequestHandler<GetScooterCommandByList, List<GetScooterByListDto>>
{
    private readonly IScooterTableRepository _scooterRepository;

    public GetScooterCommandHandlerByList(IScooterTableRepository scooterRepository)
    {
        _scooterRepository = scooterRepository;
    }

    public async Task<List<GetScooterByListDto>> Handle(GetScooterCommandByList request, CancellationToken cancellationToken)
    {
        var scooters = await _scooterRepository.GetAllScooterTablesAsync();
        return scooters.Select(s => new GetScooterByListDto
        {
            Id= s.Id,
            Name = s.Name,
            Slug = s.Slug,
            ImageUrl = s.ImageUrl
        }).ToList();
    }
}
