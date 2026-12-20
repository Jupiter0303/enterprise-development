using System.Net;

namespace Museum.Client.Services;

public sealed class UnauthorizedHandler(IServiceProvider services)
    : DelegatingHandler(new HttpClientHandler())
{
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