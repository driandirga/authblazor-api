using AuthBlazorAPI.DTOs;
using AuthBlazorAPI.Services;

namespace AuthBlazorAPI.Endpoints;

public static class AuthEndpoints
{
    public static void MapAuthEndpoints(this WebApplication app)
    {
        var group = app.MapGroup("/api/auth");

        group.MapPost("/register", (RegisterRequest request, IAuthService authService) =>
        {
            var result = authService.Register(request);
            return result.Success ? Results.Ok(result) : Results.BadRequest(result);
        });

        group.MapPost("/login", (LoginRequest request, IAuthService authService) =>
        {
            var result = authService.Login(request);
            return result.Success ? Results.Ok(result) : Results.Unauthorized();
        });
    }
}
