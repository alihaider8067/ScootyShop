using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using ScootyShop.Application.Features.Contacts.Commands.CreateContact;
using ScootyShop.Pages.Models;

namespace ScootyShop.Pages.Contact;

public class IndexModel : PageModel
{
    private readonly IMediator _mediator;

    public IndexModel(IMediator mediator)
    {
        _mediator = mediator;
    }

    [BindProperty]
    public ContactModel c { get; set; } = new();

    public bool Success { get; set; }
    public string? Message { get; set; }

    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid)
        {
            Success = false;
            Message = "Please fill in all the required details.";
            return Page();
        }
        var response = await _mediator.Send(
            new CreateContactCommand
            {
                Dto = new CreateContactDto
                {
                    Id = c .Id,
                    Name = c.Name,
                    PhoneNum = c.PhoneNum,
                    Address = c.Address,
                    Email = c.Email,
                    City = c.City
                }
            });
       
        if (response.Success)
        {
            Success = true;
            Message = response.Message ?? "Contact added successfully.";

            c = new ContactModel();
            ModelState.Clear();

            return Page();
        }

        Success = false;
        Message = response.Message ?? "Contact save failed.";

        return Page();
    }
}