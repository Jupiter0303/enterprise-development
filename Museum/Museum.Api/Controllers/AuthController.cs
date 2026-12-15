using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using Museum.Application.Auth;
using Museum.Application.Contracts.Auth;
using System.Security.Cryptography;
using System.Text;

namespace Museum.Api.Controllers;

[ApiController]
[AllowAnonymous]
[Route("api/[controller]")]
public class AuthController(
    ITokenService tokenService,
    IOptions<AdminUserOptions> adminOptions,
    ILogger<AuthController> logger) : ControllerBase
{
    [HttpPost("login")]
    public ActionResult<TokenResponse> Login(LoginRequest request)
    {
        var admin = adminOptions.Value;

        var valid = FixedTimeEquals(request.Username, admin.Username)
            & FixedTimeEquals(request.Password, admin.Password);

        if (!valid)
        {
            logger.LogWarning("HTTP POST запрос: неудачная попытка входа пользователя {Username}", request.Username);
            return Unauthorized();
        }

        logger.LogInformation("HTTP POST запрос: успешный вход пользователя {Username}", request.Username);
        return Ok(tokenService.CreateToken(admin.Username, "Admin"));
    }

    private static bool FixedTimeEquals(string left, string right) =>
        CryptographicOperations.FixedTimeEquals(Encoding.UTF8.GetBytes(left), Encoding.UTF8.GetBytes(right));
}