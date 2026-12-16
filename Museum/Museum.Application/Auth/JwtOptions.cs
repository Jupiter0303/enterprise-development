using System.ComponentModel.DataAnnotations;

namespace Museum.Application.Auth;

/// <summary>
/// Параметры настройки JWT
/// </summary>
public class JwtOptions
{
    /// <summary>
    /// Имя секции конфигурации JWT
    /// </summary>
    public const string SectionName = "Jwt";

    /// <summary>
    /// Секретный ключ подписи токенов длиной не менее 32 символов
    /// </summary>
    [Required, MinLength(32)]
    public string Key { get; init; } = string.Empty;

    /// <summary>
    /// Издатель токена
    /// </summary>
    [Required]
    public string Issuer { get; init; } = "museum-api";

    /// <summary>
    /// Аудитория токена
    /// </summary>
    [Required]
    public string Audience { get; init; } = "museum-clients";

    /// <summary>
    /// Срок действия токена в минутах
    /// </summary>
    [Range(1, 1440)]
    public int ExpiresMinutes { get; init; } = 60;
}