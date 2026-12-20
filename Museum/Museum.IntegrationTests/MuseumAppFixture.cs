using Aspire.Hosting;
using Microsoft.EntityFrameworkCore;
using Museum.Application.Contracts.Auth;
using Museum.Infrastructure.EfCore;
using System.Net.Http.Headers;
using System.Net.Http.Json;

[assembly: AssemblyFixture(typeof(Museum.IntegrationTests.MuseumAppFixture))]

namespace Museum.IntegrationTests;

/// <summary>
/// Фикстура интеграционных тестов музея
/// Запускает Aspire-приложение, ожидает готовности API
/// и предоставляет http-клиент и контекст бд
/// </summary>
public sealed class MuseumAppFixture : IAsyncLifetime
{
    private DistributedApplication? _app;
    private string _connectionString = null!;

    /// <summary>
    /// Токен отмены текущего теста
    /// </summary>
    public CancellationToken Ct => TestContext.Current.CancellationToken;

    /// <summary>
    /// http-клиент для обращения к API приложения
    /// </summary>
    public HttpClient Client { get; private set; } = null!;

    /// <summary>
    /// Инициализация фикстуры: запуск Aspire, ожидание готовности API
    /// и получение строки подключения к бд
    /// </summary>
    public async ValueTask InitializeAsync()
    {
        var ct = TestContext.Current.CancellationToken;

        var builder = await DistributedApplicationTestingBuilder
            .CreateAsync<Projects.Museum_AppHost>(ct);
        // удаляет генератор и nui 
        // генератор добавлял бы билеты в бд и ломал проверки
        // nui не нужен тестам 
        foreach (var name in new[] { "museum-generator", "museum-nui", "museum-client" })
        {
            builder.Resources.Remove(builder.Resources.Single(r => r.Name == name));
        }

        // Убирает проверку ssl сертификата для тестового клиента
        // На CI нет доверенного сертификата разработки и поэтому
        // запросы к API будут падать с UntrustedRoot
        builder.Services.ConfigureHttpClientDefaults(http =>
            http.ConfigurePrimaryHttpMessageHandler(() => new HttpClientHandler
            {
                ServerCertificateCustomValidationCallback =
                    HttpClientHandler.DangerousAcceptAnyServerCertificateValidator
            }));

        _app = await builder.BuildAsync(ct);
        await _app.StartAsync(ct);

        await _app.ResourceNotifications
            .WaitForResourceHealthyAsync("api", ct)
            .WaitAsync(TimeSpan.FromMinutes(3), ct);

        _connectionString = (await _app.GetConnectionStringAsync("museum", ct))!;

        Client = _app.CreateHttpClient("api");
        await AuthenticateAsync(Client, ct);

    }

    /// <summary>
    /// Создать контекст базы данных для прямых запросов к ней
    /// </summary>
    public MuseumDbContext CreateDbContext() =>
        new(new DbContextOptionsBuilder<MuseumDbContext>()
            .UseMySql(_connectionString, new MySqlServerVersion(new Version(9, 0, 0)))
            .Options);

    /// <summary>
    /// Освобождает ресурсы http-клиента и тестового Aspire-приложения
    /// </summary>
    /// <returns></returns>
    public async ValueTask DisposeAsync()
    {
        Client?.Dispose();
        if (_app is not null)
            await _app.DisposeAsync();
    }

    /// <summary>
    /// Выполнить вход под учётными данными администратора,
    /// полученными из AppHost и
    /// устанавить Bearer-токен в заголовок по умолчанию клиента
    /// </summary>
    /// <param name="client">HTTP-клиент тестового API</param>
    /// <param name="ct">Токен отмены</param>
    private static async Task AuthenticateAsync(HttpClient client, CancellationToken ct)
    {
        var response = await client.PostAsJsonAsync(
            "/api/auth/login",
            new LoginRequest("admin", "admin"),
            TestJson.Options,
            ct);
        response.EnsureSuccessStatusCode();

        var token = await response.Content.ReadFromJsonAsync<TokenResponse>(TestJson.Options, ct);
        client.DefaultRequestHeaders.Authorization =
            new AuthenticationHeaderValue("Bearer", token!.AccessToken);
    }
}