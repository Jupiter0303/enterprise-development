using System.Net;

namespace Museum.Client.Services;

/// <summary>
/// Обработчик http-запросов
/// при ответе 401 выполняет выход из системы
/// </summary>
/// <param name="services">Провайдер сервисов</param>
public sealed class UnauthorizedHandler(IServiceProvider services)
    : DelegatingHandler(new HttpClientHandler())
{
    /// <inheritdoc/>
    protected override async Task<HttpResponseMessage> SendAsync(
        HttpRequestMessage request, CancellationToken cancellationToken)
    {
        var response = await base.SendAsync(request, cancellationToken);

        if (response.StatusCode == HttpStatusCode.Unauthorized
            && request.RequestUri?.AbsolutePath != "/api/auth/login")
        {
            await services.GetRequiredService<AuthService>().LogoutAsync();
        }

        return response;
    }
}