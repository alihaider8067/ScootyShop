
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using ScootyShop.Infrastructure.Identity.Database;
using ScootyShop.Pages.Models;

namespace ScootyShop.Pages.Admin.Auth;

public class RegisterModel : PageModel
{
    private readonly UserManager<ApplicationUser> _userManager;

    public RegisterModel(UserManager<ApplicationUser> userManager)
    {
        _userManager = userManager;
    }

    [BindProperty]
    public RegisterInputModel Register { get; set; } = new();

    public void OnGet()
    {
    }


    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid)
        {
            return Page();
        }

        var user = new ApplicationUser
        {
            UserName = Register.UserName,
            Email = Register.Email
        };

        var result = await _userManager.CreateAsync(
            user,
            Register.Password
        );

        if (!result.Succeeded)
        {
            foreach (var error in result.Errors)
            {
                ModelState.AddModelError("", error.Description);
            }

            return Page();
        }

        var roleResult = await _userManager.AddToRoleAsync(
            user,
            "Administrator"
        );

        if (!roleResult.Succeeded)
        {
            foreach (var error in roleResult.Errors)
            {
                ModelState.AddModelError("", error.Description);
            }

            return Page();
        }

        return RedirectToPage("/Admin/Auth/Login");
    }

}
