using MediatR;
using ScootyShop.Application.Responses;
using ScootyShop.Pages.Models;

namespace ScootyShop.Application.Features.Contacts.Commands.CreateContact;

public class CreateContactCommand : IRequest<BaseCommandResponse>
{
    public CreateContactDto Dto { get; set; }
}
