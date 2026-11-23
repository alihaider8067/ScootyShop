
using MediatR;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using ScootyShop.Application.Contracts.Identity;
using ScootyShop.Application.Contracts.Persistence;
using ScootyShop.Application.Features.Scooters.Commands.CreateScooterTable;
using ScootyShop.Infrastructure.Identity;
using ScootyShop.Infrastructure.Identity.Database;
using ScootyShop.Persistence.Repositories;

var builder = WebApplication.CreateBuilder(args);

// 1. Main Application Database
builder.Services.AddDbContext<
    ScootyShop.Persistence.DataBase.ApplicationDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("ScootyShopConnection")
    ));

// 2. Identity Database
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("IdentityConnection")
    ));

// 3. Identity
builder.Services
    .AddIdentity<ApplicationUser, IdentityRole>()
    .AddEntityFrameworkStores<ApplicationDbContext>()
    .AddDefaultTokenProviders();

// 4. Cookie
builder.Services.ConfigureApplicationCookie(options =>
{
    options.LoginPath = "/Admin/Auth/Login";
    options.AccessDeniedPath = "/Admin/Auth/AccessDenied";
    options.ExpireTimeSpan = TimeSpan.FromHours(8);
    options.SlidingExpiration = true;
});

// 5. Authorization
builder.Services.AddAuthorization(options =>
{
    options.AddPolicy("AdminOnly", policy =>
    {
        policy.RequireRole("Administrator");
    });
});

// 6. Razor Pages
builder.Services.AddRazorPages(options =>
{
    options.Conventions.AuthorizeFolder("/Admin", "AdminOnly");
    options.Conventions.AllowAnonymousToFolder("/Admin/Auth");
});

// 7. MediatR
builder.Services.AddMediatR(
    typeof(CreateScooterTableCommand).Assembly
);

// 8. Repositories
builder.Services.AddScoped<IScooterTableRepository, ScooterTableRepository>();
builder.Services.AddScoped<IScooterSpecRepository, ScooterSpecRepository>();
builder.Services.AddScoped<IContactRepository, ContactRepository>();

var app = builder.Build();

// 9. Seed Roles
// 9. Seed Roles
using (var scope = app.Services.CreateScope())
{
    try
    {
        await IdentitySeeder.SeedRolesAsync(scope.ServiceProvider);
    }
    catch (Exception ex)
    {
        Console.WriteLine(ex.InnerException?.Message ?? ex.Message);
        throw;
    }
}

// 10. Middleware
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.MapRazorPages();

app.Run();
