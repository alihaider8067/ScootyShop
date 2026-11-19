
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using ScootyShop.Infrastructure.Identity.Database;
using ScootyShop.Pages.Models;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
namespace ScootyShop.Pages.Admin.Auth;
public class LoginModel : PageModel
{
    private readonly SignInManager<ApplicationUser> _signInManager;

    public LoginModel(
        SignInManager<ApplicationUser> signInManager)
    {
        _signInManager = signInManager;
    }

    [BindProperty]
    public LoginInputModel Input { get; set; } = new();

    public void OnGet()
    {
    }

     public async Task<IActionResult> OnPostLogoutAsync()
        {
            await HttpContext.SignOutAsync();

            foreach (var cookie in Request.Cookies.Keys)
            {
                if (cookie.StartsWith(".AspNetCore") || cookie.StartsWith("Identity"))
                    Response.Cookies.Delete(cookie);
            }

            return RedirectToPage("/Admin/Auth/Login");
        }
    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid)
            return Page();

        var user = await _signInManager.UserManager
            .FindByEmailAsync(Input.Email);

        if (user == null)
        {
            ModelState.AddModelError("", "Invalid email or password.");
            return Page();
        }

        var result = await _signInManager.PasswordSignInAsync(
            user.UserName!,
            Input.Password,
            true,
            lockoutOnFailure: false
        );

        if (result.Succeeded)
        {
            return RedirectToPage("/Admin/Index");
        }

        ModelState.AddModelError("", "Invalid email or password.");

        return Page();
    }

}
