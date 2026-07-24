using AuthBlazorAPI.DTOs;

namespace AuthBlazorAPI.Services;

public interface IAuthService
{
    AuthResponse Register(RegisterRequest request);
    AuthResponse Login(LoginRequest request);
}
