namespace JwtAuthDemo.Application.Options;

// Bound from the "Jwt" section of appsettings.json. Used by Infrastructure to
// SIGN tokens and by the API to VALIDATE them - same values on both sides.
public class JwtSettings
{
    public const string SectionName = "Jwt";

    public string Key { get; set; } = string.Empty;
    public string Issuer { get; set; } = string.Empty;
    public string Audience { get; set; } = string.Empty;
    public int ExpiryMinutes { get; set; } = 60;
}
