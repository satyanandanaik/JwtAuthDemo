using JwtAuthDemo.Application.Abstractions;
using JwtAuthDemo.Application.DTOs;
using JwtAuthDemo.Domain.Entities;

namespace JwtAuthDemo.Application.Services;

// All the auth business rules live here, in plain C#, with zero knowledge of
// SQL or HTTP. It only talks to interfaces, so it is easy to read and test.
public class AuthService : IAuthService
{
    private readonly IUserRepository _users;
    private readonly IPasswordHasher _hasher;
    private readonly IJwtTokenGenerator _tokens;

    public AuthService(IUserRepository users, IPasswordHasher hasher, IJwtTokenGenerator tokens)
    {
        _users = users;
        _hasher = hasher;
        _tokens = tokens;
    }

    public async Task<LoginResponse?> RegisterAsync(RegisterRequest request, CancellationToken ct = default)
    {
        if (await _users.ExistsAsync(request.Username, ct))
            return null; // username already taken

        var user = new User
        {
            Username = request.Username,
            PasswordHash = _hasher.Hash(request.Password),
            Role = string.IsNullOrWhiteSpace(request.Role) ? "User" : request.Role!
        };

        await _users.AddAsync(user, ct);

        var (token, expires) = _tokens.Generate(user);
        return new LoginResponse(token, expires);
    }

    public async Task<LoginResponse?> LoginAsync(LoginRequest request, CancellationToken ct = default)
    {
        var user = await _users.GetByUsernameAsync(request.Username, ct);
        if (user is null || !_hasher.Verify(request.Password, user.PasswordHash))
            return null; // invalid credentials

        var (token, expires) = _tokens.Generate(user);
        return new LoginResponse(token, expires);
    }
}
