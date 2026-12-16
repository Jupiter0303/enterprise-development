using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;
using Museum.Application.Contracts.Auth;
using System.Security.Claims;
using System.Text;

namespace Museum.Application.Auth;

/// <summary>
/// Сервис создания JWT с указанными данными пользователя
/// </summary>
/// <param name="options">Параметры создания и подписи JWT</param>
public class TokenService(IOptions<JwtOptions> options) : ITokenService
{
    /// <inheritdoc/>
    public TokenResponse CreateToken(string username, string role)
    {
        var settings = options.Value;
        var expiresAt = DateTime.UtcNow.AddMinutes(settings.ExpiresMinutes);

        var descriptor = new SecurityTokenDescriptor
        {
            Subject = new ClaimsIdentity([
                new Claim(ClaimTypes.Name, username),
                new Claim(ClaimTypes.Role, role)
            ]),
            Issuer = settings.Issuer,
            Audience = settings.Audience,
            Expires = expiresAt,
            SigningCredentials = new SigningCredentials(
                new SymmetricSecurityKey(Encoding.UTF8.GetBytes(settings.Key)),
                SecurityAlgorithms.HmacSha256)
        };

        var token = new JsonWebTokenHandler().CreateToken(descriptor);
        return new TokenResponse(token, expiresAt);
    }
}