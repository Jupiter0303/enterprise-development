using System.ComponentModel.DataAnnotations;

namespace Museum.Application.Auth;

public class JwtOptions
{
    public const string SectionName = "Jwt";

    [Required, MinLength(32)]
    public string Key { get; init; } = string.Empty;

    [Required]
    public string Issuer { get; init; } = "museum-api";

    [Required]
    public string Audience { get; init; } = "museum-clients";

    [Range(1, 1440)]
    public int ExpiresMinutes { get; init; } = 60;
}