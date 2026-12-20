using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Security.Claims;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.JSInterop;
using Museum.Application.Contracts.Auth;

namespace Museum.Client.Services;

public sealed class AuthService(HttpClient http, IJSRuntime js, NavigationManager navigation)
    : AuthenticationStateProvider
{
    private const string TokenKey = "museum.token";
    private const string UserKey = "museum.user";

    private ClaimsPrincipal _user = new(new ClaimsIdentity());
    private bool _restored;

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

    public async Task LogoutAsync()
    {
        await js.InvokeVoidAsync("localStorage.removeItem", TokenKey);
        await js.InvokeVoidAsync("localStorage.removeItem", UserKey);

        http.DefaultRequestHeaders.Authorization = null;
        _user = new ClaimsPrincipal(new ClaimsIdentity());
        NotifyAuthenticationStateChanged(Task.FromResult(new AuthenticationState(_user)));

        navigation.NavigateTo("login");
    }

    private void SetUser(string token, string name)
    {
        http.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
        _user = new ClaimsPrincipal(new ClaimsIdentity([new Claim(ClaimTypes.Name, name)], "jwt"));
    }
}