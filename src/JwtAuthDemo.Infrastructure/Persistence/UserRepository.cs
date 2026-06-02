using JwtAuthDemo.Application.Abstractions;
using JwtAuthDemo.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace JwtAuthDemo.Infrastructure.Persistence;

// The concrete implementation of the Application's IUserRepository contract,
// backed by EF Core + SQL Server.
public class UserRepository : IUserRepository
{
    private readonly AppDbContext _db;

    public UserRepository(AppDbContext db) => _db = db;

    public Task<User?> GetByUsernameAsync(string username, CancellationToken ct = default) =>
        _db.Users.FirstOrDefaultAsync(u => u.Username == username, ct);

    public Task<bool> ExistsAsync(string username, CancellationToken ct = default) =>
        _db.Users.AnyAsync(u => u.Username == username, ct);

    public async Task AddAsync(User user, CancellationToken ct = default)
    {
        _db.Users.Add(user);
        await _db.SaveChangesAsync(ct);
    }
}
