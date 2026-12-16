using System.ComponentModel.DataAnnotations;

namespace Museum.Application.Contracts.Auth;

/// <summary>
/// Данные для входа пользователя
/// </summary>
/// <param name="Username">Имя пользователя</param>
/// <param name="Password">Пароль пользователя</param>
public record LoginRequest(
    [Required] string Username,
    [Required] string Password);