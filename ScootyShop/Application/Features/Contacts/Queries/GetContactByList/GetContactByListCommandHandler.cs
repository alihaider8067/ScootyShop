using MediatR;
using ScootyShop.Application.Contracts.Persistence;
using ScootyShop.Application.Features.Scooters.Queries.GetScooterTableByList;

namespace ScootyShop.Application.Features.Contacts.Queries.GetContactByList;

public class GetContactByListCommandHandler : IRequestHandler<GetContactByListCommand, List<GetContactByListDto>>
{
    private IContactRepository _contactRepository;

    public GetContactByListCommandHandler(IContactRepository contactRepository)
    {
        _contactRepository = contactRepository;
    }
    public async Task<List<GetContactByListDto>> Handle(GetContactByListCommand request, CancellationToken cancellationToken)
    {
        var scooters = await _contactRepository.GetAllContactsAsync();
        return scooters.Select(s => new GetContactByListDto
        {
            Id = s.Id,
            Name = s.Name,
            PhoneNum = s.PhoneNum,
            Address = s.Address,
            Email = s.Email,
            City = s.City

        }).ToList();
    }
}
