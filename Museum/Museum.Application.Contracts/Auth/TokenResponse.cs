namespace Museum.Application.Contracts.Auth;

public record TokenResponse(string AccessToken, DateTime ExpiresAt);