using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using Museum.Application.Auth;
using Museum.Application.Contracts.Auth;
using System.Security.Cryptography;
using System.Text;

namespace Museum.Api.Controllers;

/// <summary>
/// Контроллер аутентификации
/// </summary>
/// <param name="tokenService">Сервис создания токенов доступа</param>
/// <param name="adminOptions">Настройки учётной записи администратора</param>
/// <param name="logger">Логгер</param>
[ApiController]
[AllowAnonymous]
[Route("api/[controller]")]
public class AuthController(
    ITokenService tokenService,
    IOptions<AdminUserOptions> adminOptions,
    ILogger<AuthController> logger) : ControllerBase
{
    /// <summary>
    /// Проверить учётные данные и выдать токен доступа
    /// </summary>
    /// <param name="request">Имя пользователя и пароль</param>
    /// <response code="200">Токен доступа</response>
    /// <response code="400">Запрос не прошёл проверку модели</response>
    /// <response code="401">Неверные учётные данные</response>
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