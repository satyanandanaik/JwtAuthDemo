namespace JwtAuthDemo.Application.DTOs;

public record RegisterRequest(string Username, string Password, string? Role);

public record LoginRequest(string Username, string Password);

public record LoginResponse(string AccessToken, int ExpiresIn, string TokenType = "Bearer");
