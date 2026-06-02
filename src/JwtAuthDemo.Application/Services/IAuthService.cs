using JwtAuthDemo.Application.DTOs;

namespace JwtAuthDemo.Application.Services;

public interface IAuthService
{
    // Returns null when the username is already taken.
    Task<LoginResponse?> RegisterAsync(RegisterRequest request, CancellationToken ct = default);

    // Returns null when credentials are invalid.
    Task<LoginResponse?> LoginAsync(LoginRequest request, CancellationToken ct = default);
}
