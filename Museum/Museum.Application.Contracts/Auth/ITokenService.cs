namespace Museum.Application.Contracts.Auth;

/// <summary>
/// Интерфейс создания токенов доступа
/// </summary>
public interface ITokenService
{
    /// <summary>
    /// Создать токен доступа для пользователя
    /// </summary>
    /// <param name="username">Имя пользователя</param>
    /// <param name="role">Роль пользователя</param>
    /// <returns>Сгенерованный токен</returns>
    public TokenResponse CreateToken(string username, string role);
}