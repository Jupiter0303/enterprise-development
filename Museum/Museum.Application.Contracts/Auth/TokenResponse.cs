namespace Museum.Application.Contracts.Auth;

/// <summary>
/// Результат выдачи токена доступа
/// </summary>
/// <param name="AccessToken">Токен доступа</param>
/// <param name="ExpiresAt">Время истечения токена</param>
public record TokenResponse(string AccessToken, DateTime ExpiresAt);