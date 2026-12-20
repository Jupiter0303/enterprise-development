using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Security.Claims;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.JSInterop;
using Museum.Application.Contracts.Auth;

namespace Museum.Client.Services;

/// <summary>
/// Сервис аутентификации
/// выполняет вход и выход, хранит jwt в localStorage браузера
/// </summary>
/// <param name="http">http-клиент для запросов к api</param>
/// <param name="js">Средство вызова JavaScript для работы с localStorage</param>
/// <param name="navigation">Менеджер навигации для перехода на страницу входа</param>
public sealed class AuthService(HttpClient http, IJSRuntime js, NavigationManager navigation)
    : AuthenticationStateProvider
{
    // ключи, под которыми токен и имя пользователя лежат в localStorage
    private const string TokenKey = "museum.token";
    private const string UserKey = "museum.user";

    // текущий пользователь, до входа анонимный
    private ClaimsPrincipal _user = new(new ClaimsIdentity());
    // признак того, что сохранённая сессия уже восстановлена из localStorage
    private bool _restored;

    /// <inheritdoc/>
    public override async Task<AuthenticationState> GetAuthenticationStateAsync()
    {
        if (!_restored)
        {
            _restored = true;
            var token = await js.InvokeAsync<string?>("localStorage.getItem", TokenKey);
            var name = await js.InvokeAsync<string?>("localStorage.getItem", UserKey);
            if (!string.IsNullOrEmpty(token) && !string.IsNullOrEmpty(name))
            {
                SetUser(token, name);
            }
        }

        return new AuthenticationState(_user);
    }

    /// <summary>
    /// Войти в систему
    /// отправляет логин и пароль, сохраняет полученный токен
    /// и обновляет состояние авторизации
    /// </summary>
    /// <param name="username">Логин</param>
    /// <param name="password">Пароль</param>
    /// <exception cref="HttpRequestException">Сервер отклонил вход, например при неверном пароле</exception>
    /// <exception cref="InvalidOperationException">Сервер не вернул токен</exception>
    public async Task LoginAsync(string username, string password)
    {
        using var response = await http.PostAsJsonAsync(
            "api/auth/login",
            new LoginRequest(username, password),
            ApiJson.Options);
        response.EnsureSuccessStatusCode();

        var result = await response.Content.ReadFromJsonAsync<TokenResponse>(ApiJson.Options);
        if (string.IsNullOrWhiteSpace(result?.AccessToken))
            throw new InvalidOperationException("Сервер не вернул токен");

        await js.InvokeVoidAsync("localStorage.setItem", TokenKey, result.AccessToken);
        await js.InvokeVoidAsync("localStorage.setItem", UserKey, username);

        SetUser(result.AccessToken, username);
        NotifyAuthenticationStateChanged(Task.FromResult(new AuthenticationState(_user)));
    }

    /// <summary>
    /// Выйти из системы
    /// удаляет токен и возвращает пользователя на страницу входа
    /// </summary>
    public async Task LogoutAsync()
    {
        await js.InvokeVoidAsync("localStorage.removeItem", TokenKey);
        await js.InvokeVoidAsync("localStorage.removeItem", UserKey);

        http.DefaultRequestHeaders.Authorization = null;
        _user = new ClaimsPrincipal(new ClaimsIdentity());
        NotifyAuthenticationStateChanged(Task.FromResult(new AuthenticationState(_user)));

        navigation.NavigateTo("login");
    }

    /// <summary>
    /// Подставить токен в заголовок запросов и создаёт текущего пользователя
    /// </summary>
    /// <param name="token">jwt</param>
    /// <param name="name">Имя пользователя</param>
    private void SetUser(string token, string name)
    {
        http.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
        _user = new ClaimsPrincipal(new ClaimsIdentity([new Claim(ClaimTypes.Name, name)], "jwt"));
    }
}