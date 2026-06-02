using JwtAuthDemo.Application.Abstractions;
using JwtAuthDemo.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace JwtAuthDemo.Infrastructure.Persistence;

public static class DbSeeder
{
    // Creates the database (if missing) and inserts two demo users so the API
    // is immediately testable. In production you would use EF Core migrations.
    public static async Task InitialiseAsync(IServiceProvider services)
    {
        using var scope = services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        var hasher = scope.ServiceProvider.GetRequiredService<IPasswordHasher>();

        await db.Database.EnsureCreatedAsync();

        if (!await db.Users.AnyAsync())
        {
            db.Users.AddRange(
                new User { Username = "admin", PasswordHash = hasher.Hash("admin123"), Role = "Admin" },
                new User { Username = "user", PasswordHash = hasher.Hash("user123"), Role = "User" });
            await db.SaveChangesAsync();
        }
    }
}
