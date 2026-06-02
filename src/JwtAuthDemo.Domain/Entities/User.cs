namespace JwtAuthDemo.Domain.Entities;

// The core business object. Domain has NO dependencies on EF Core, ASP.NET,
// or any framework - that is the heart of Clean Architecture.
public class User
{
    public int Id { get; set; }
    public string Username { get; set; } = string.Empty;

    // We never store the raw password - only a salted hash.
    public string PasswordHash { get; set; } = string.Empty;

    public string Role { get; set; } = "User";
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
}
