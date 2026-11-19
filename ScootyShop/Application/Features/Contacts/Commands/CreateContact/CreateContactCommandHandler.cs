using MediatR;
using ScootyShop.Application.Contracts.Persistence;
using ScootyShop.Application.Responses;
using ScootyShop.Domain.Entities;

namespace ScootyShop.Application.Features.Contacts.Commands.CreateContact;

public class CreateContactCommandHandler
    : IRequestHandler<CreateContactCommand, BaseCommandResponse>
{
    private readonly IContactRepository _contactRepository;
    public CreateContactCommandHandler(IContactRepository contactRepository)
    {
        _contactRepository = contactRepository;
        
    }

    public async Task<BaseCommandResponse> Handle(CreateContactCommand request, CancellationToken cancellationToken)
    {
        var response = new BaseCommandResponse();
        var create = request.Dto;
      
        var contact = new Contact
        {
            Id = Guid.NewGuid(),
            Name = create.Name,
            PhoneNum = create.PhoneNum,
            Email = create.Email,
            Address = create.Address,
            City = create.City
        };

        await _contactRepository.AddContactAsync(contact,cancellationToken);
   

        response.Success = true;
        response.Id = contact.Id;
        response.Message = "Contact create Successful";
        return response;
    }

   
}
