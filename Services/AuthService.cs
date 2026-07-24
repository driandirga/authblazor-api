using System.Security.Cryptography;
using System.Text;
using AuthBlazorAPI.DTOs;
using AuthBlazorAPI.Models;

namespace AuthBlazorAPI.Services;

public class AuthService : IAuthService
{
    // In-memory user store (singleton lifetime ensures it persists for the app's lifetime)
    private readonly List<User> _users = new();
    private int _nextId = 1;

    public AuthResponse Register(RegisterRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Username) || string.IsNullOrWhiteSpace(request.Password))
            return new AuthResponse { Success = false, Message = "Username and password are required." };

        if (request.Username.Length < 8)
            return new AuthResponse { Success = false, Message = "Username must be at least 8 characters long." };

        if (request.Password.Length < 6)
            return new AuthResponse { Success = false, Message = "Password must be at least 6 characters long." };

        if (_users.Any(u => u.Username.Equals(request.Username, StringComparison.OrdinalIgnoreCase)))
            return new AuthResponse { Success = false, Message = "Username already exists." };

        _users.Add(new User
        {
            Id = _nextId++,
            Username = request.Username,
            PasswordHash = HashPassword(request.Password)
        });

        return new AuthResponse { Success = true, Message = "Registration successful." };
    }

    public AuthResponse Login(LoginRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Username) || string.IsNullOrWhiteSpace(request.Password))
            return new AuthResponse { Success = false, Message = "Username and password are required." };

        if (request.Username.Length < 8)
            return new AuthResponse { Success = false, Message = "Username must be at least 8 characters long." };

        if (request.Password.Length < 6)
            return new AuthResponse { Success = false, Message = "Password must be at least 6 characters long." };

        var user = _users.FirstOrDefault(u => u.Username.Equals(request.Username, StringComparison.OrdinalIgnoreCase));
        if (user is null || user.PasswordHash != HashPassword(request.Password))
            return new AuthResponse { Success = false, Message = "Invalid username or password." };

        return new AuthResponse { Success = true, Message = "Login successful." };
    }

    private static string HashPassword(string password)
    {
        var bytes = SHA256.HashData(Encoding.UTF8.GetBytes(password));
        return Convert.ToHexString(bytes);
    }
}
