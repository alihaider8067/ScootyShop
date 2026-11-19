using MediatR;
using ScootyShop.Application.Contracts.Persistence;

namespace ScootyShop.Application.Features.Scooters.Queries.GetScooterTableById
{
    public class GetScooterCommandHandlerById : IRequestHandler<GetScooterCommandById, GetScooterByIdDto>
    {
        private readonly IScooterTableRepository _scooterTableRepository;
        public GetScooterCommandHandlerById(IScooterTableRepository scooterTableRepository)
        {
            _scooterTableRepository = scooterTableRepository;
        }
        public async Task<GetScooterByIdDto> Handle(GetScooterCommandById request, CancellationToken cancellationToken)
        {
            var scooter = await _scooterTableRepository.GetScooterTableByIdAsync(request.ScooterId);
            if (scooter == null)
            {
                return null; 
            }
            return new GetScooterByIdDto
            {
                Name = scooter.Name,
                ImageUrl = scooter.ImageUrl
            };
        }
    }

}
