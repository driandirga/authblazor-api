using AuthBlazorAPI.Endpoints;
using AuthBlazorAPI.Services;

var builder = WebApplication.CreateBuilder(args);

// Register services
builder.Services.AddSingleton<IAuthService, AuthService>();

// CORS — allow the Blazor WASM frontend (any origin during development)
builder.Services.AddCors(options =>
{
    options.AddPolicy("BlazorClient", policy =>
    {
        policy.AllowAnyOrigin()
            .AllowAnyHeader()
            .AllowAnyMethod();
    });
});

var app = builder.Build();

app.UseCors("BlazorClient");

app.MapAuthEndpoints();

app.Run();
