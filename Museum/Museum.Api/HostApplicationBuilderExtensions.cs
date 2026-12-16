using Museum.Infrastructure.Nats;

namespace Museum.Api;

/// <summary>
/// Расширения для подключения NATS-консьюмера билетов в API
/// </summary>
public static class HostApplicationBuilderExtensions
{
    /// <summary>
    /// Подключает клиент NATS и консьюмер билетов
    /// </summary>
    /// <param name="builder">Билдер приложения</param>
    /// <returns>Билдер приложения для дальнейшей настройки</returns>
    public static IHostApplicationBuilder AddNatsTicketConsumer(this IHostApplicationBuilder builder)
    {
        builder.AddNatsClient("museum-nats", options => options with { RetryOnInitialConnect = true });
        builder.Services.AddNatsConsumer();

        return builder;
    }
}