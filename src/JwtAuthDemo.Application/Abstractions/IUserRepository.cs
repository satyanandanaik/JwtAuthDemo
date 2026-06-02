using JwtAuthDemo.Domain.Entities;

namespace JwtAuthDemo.Application.Abstractions;

// Application defines WHAT it needs (the contract). Infrastructure decides HOW
// (EF Core + SQL Server). This keeps business logic free of database concerns.
public interface IUserRepository
{
    Task<User?> GetByUsernameAsync(string username, CancellationToken ct = default);
    Task<bool> ExistsAsync(string username, CancellationToken ct = default);
    Task AddAsync(User user, CancellationToken ct = default);
}
