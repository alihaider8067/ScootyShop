using ScootyShop.Application.Models;

namespace ScootyShop.Application.Contracts.Identity;

public interface IAuthService 
{
    Task<AuthResponse> Login(AuthRequest request);
    Task<RegistrationResponse> Register(RegistrationRequest request);
}
