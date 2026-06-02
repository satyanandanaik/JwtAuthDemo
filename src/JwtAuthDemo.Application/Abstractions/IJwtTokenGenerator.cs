using JwtAuthDemo.Domain.Entities;

namespace JwtAuthDemo.Application.Abstractions;

public interface IJwtTokenGenerator
{
    // Returns (token string, seconds until expiry).
    (string Token, int ExpiresInSeconds) Generate(User user);
}
