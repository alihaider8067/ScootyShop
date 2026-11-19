using System.Text.RegularExpressions;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using ScootyShop.Application.Features.Scooters.Commands.CreateScooterTable;
using ScootyShop.Application.Features.Scooters.Commands.DeleteScooterTable;
using ScootyShop.Application.Features.Scooters.Commands.UpdateScooterTable;
using ScootyShop.Application.Features.Scooters.Queries.GetScooterTableByList;
using ScootyShop.Pages.Models;
using ScootyShop.Application.Features.Scooters.Commands.CreateScooterTable;
namespace ScootyShop.Pages.Admin.Scooter.CreateScooter;

public class IndexModel : PageModel
{
    private const long MaxImageBytes = 2 * 1024 * 1024; // 2 MB
    private static readonly string[] AllowedExtensions = { ".jpg", ".jpeg", ".png", ".webp" };

    private readonly IMediator _mediator;
    private readonly IWebHostEnvironment _env;

    public IndexModel(IMediator mediator, IWebHostEnvironment env)
    {
        _mediator = mediator;
        _env = env;
    }

  
    [BindProperty]
    public CreateScooterDto ScooterDto { get; set; } = new();


    public List<ScooterRow> Rows { get; set; } = new();

    public string? CurrentImageUrl { get; set; }

    [TempData]
    public string? SuccessMessage { get; set; }

    public async Task OnGetAsync()
    {
        await LoadAsync();
    }

   
    public async Task<IActionResult> OnGetEditAsync(Guid id)
    {
        ModelState.Clear();

        var all = await _mediator.Send(new GetScooterCommandByList());
        var scooter = all.FirstOrDefault(x => x.Id == id);

        if (scooter == null)
            return NotFound();

        ScooterDto = new CreateScooterDto
        {
            Id = scooter.Id,
            Name = scooter.Name,
            Slug = scooter.Slug
        };

        await LoadAsync();
        return Page();
    }

  
    public async Task<IActionResult> OnPostAsync()
    {
     
        if (ScooterDto.ImageFile != null && ScooterDto.ImageFile.Length > 0)
        {
            var ext = Path.GetExtension(ScooterDto.ImageFile.FileName).ToLowerInvariant();

            if (!AllowedExtensions.Contains(ext))
                ModelState.AddModelError("ScooterDto.ImageFile", "Only JPG, PNG or WEBP images are allowed.");
            else if (ScooterDto.ImageFile.Length > MaxImageBytes)
                ModelState.AddModelError("ScooterDto.ImageFile", "Image must be 2 MB or smaller.");
        }

        
        if (string.IsNullOrWhiteSpace(ScooterDto.Name))
            ModelState.AddModelError("ScooterDto.Name", "Scooter name is required.");
        else if (string.IsNullOrEmpty(Slugify(ScooterDto.Name)))
            ModelState.AddModelError("ScooterDto.Name", "Name must contain letters or numbers.");

        if (!ModelState.IsValid)
        {
            await LoadAsync();
            return Page();
        }

        
        string? imageUrl = null;
        if (ScooterDto.ImageFile != null && ScooterDto.ImageFile.Length > 0)
        {
            imageUrl = await SaveImageAsync(ScooterDto.ImageFile);
        }

        bool success;
        string? message;

        if (ScooterDto.Id != Guid.Empty)
        {
          
            var response = await _mediator.Send(new UpdateScooterCommand
            {
                Id = ScooterDto.Id,
                UpdateScooterDto = new UpdateScooterDto
                {
                    Name = ScooterDto.Name!,
                    ImageUrl = imageUrl
                }
            });

            success = response.Success;
            message = response.Message ?? (success ? "Scooter updated." : "Update failed.");
        }
        else
        {
           
            var response = await _mediator.Send(new CreateScooterTableCommand
            {
                ScooterDto = new CreateScooterDto
                {
                    Name = ScooterDto.Name!,
                    Slug = Slugify(ScooterDto.Name!),
                    ImageUrl = imageUrl
                }
            });

            success = response.Success;
            message = response.Message ?? (success ? "Scooter added." : "Save failed.");
        }

        if (success)
        {
            SuccessMessage = message;
            return RedirectToPage();
        }

       
        ModelState.Clear();
        ModelState.AddModelError("", message!);

        await LoadAsync();
        return Page();
    }

    public async Task<IActionResult> OnPostDeleteAsync(Guid id)
    {
        var response = await _mediator.Send(new DeleteScooterCommand { Id = id });

        if (response.Success)
        {
            SuccessMessage = response.Message ?? "Scooter deleted.";
            return RedirectToPage();
        }

        ModelState.AddModelError("", response.Message ?? "Delete failed.");
        ScooterDto = new CreateScooterDto();

        await LoadAsync();
        return Page();
    }

    private async Task LoadAsync()
    {
        var all = await _mediator.Send(new GetScooterCommandByList());

        Rows = all
            .Select(x => new ScooterRow
            {
                Id = x.Id,
                Name = x.Name,
                Slug = x.Slug,
                ImageUrl = x.ImageUrl
            })
            .OrderBy(x => x.Name)
            .ToList();

        if (ScooterDto.Id != Guid.Empty)
        {
            CurrentImageUrl = Rows.FirstOrDefault(r => r.Id == ScooterDto.Id)?.ImageUrl;
        }
    }


    private static string Slugify(string? text)
    {
        if (string.IsNullOrWhiteSpace(text))
            return string.Empty;

        var s = text.Trim().ToLowerInvariant();
        s = Regex.Replace(s, @"[^a-z0-9\s-]", "");
        s = Regex.Replace(s, @"[\s-]+", "-").Trim('-');
        return s;
    }

    private async Task<string> SaveImageAsync(IFormFile file)
    {
        var folder = Path.Combine(_env.WebRootPath, "uploads", "scooters");
        Directory.CreateDirectory(folder);

        var fileName = $"{Guid.NewGuid()}{Path.GetExtension(file.FileName).ToLowerInvariant()}";
        var fullPath = Path.Combine(folder, fileName);

        await using var stream = new FileStream(fullPath, FileMode.Create);
        await file.CopyToAsync(stream);


        return $"/uploads/scooters/{fileName}";
    }


    public class ScooterRow
    {
        public Guid Id { get; set; }
        public string? Name { get; set; }
        public string? Slug { get; set; }
        public string? ImageUrl { get; set; }
    }
}
