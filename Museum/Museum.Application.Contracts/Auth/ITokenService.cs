using Museum.Application.Contracts.Auth;


namespace Museum.Application.Contracts.Auth;
public interface ITokenService
{
    public TokenResponse CreateToken(string username, string role);
}