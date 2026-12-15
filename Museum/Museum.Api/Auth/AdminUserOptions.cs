using System.ComponentModel.DataAnnotations;

namespace Museum.Api.Auth;

public class AdminUserOptions
{
    public const string SectionName = "Auth:Admin";

    [Required]
    public string Username { get; init; } = string.Empty;

    [Required]
    public string Password { get; init; } = string.Empty;
}