using System.ComponentModel.DataAnnotations;

namespace Museum.Application.Auth;

/// <summary>
/// Параметры учётной записи администратора
/// </summary>
public class AdminUserOptions
{
    /// <summary>
    /// Имя секции конфигурации учётной записи администратора
    /// </summary>
    public const string SectionName = "Auth:Admin";

    /// <summary>
    /// Имя администратора
    /// </summary>
    [Required]
    public string Username { get; init; } = string.Empty;

    /// <summary>
    /// Пароль администратора
    /// </summary>
    [Required]
    public string Password { get; init; } = string.Empty;
}