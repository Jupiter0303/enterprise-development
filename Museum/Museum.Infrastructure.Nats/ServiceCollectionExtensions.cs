using Microsoft.Extensions.DependencyInjection;

namespace Museum.Infrastructure.Nats;

/// <summary>
/// Расширения для регистрации консьюмера NATS в DI-контейнере
/// </summary>
public static class ServiceCollectionExtensions
{
    /// <summary>
    /// Зарегистрировать настройки и фоновый сервис консьюмера NATS
    /// </summary>
    /// <param name="services">Коллекция сервисов</param>
    /// <returns>Коллекция сервисов с зарегистрированным консьюмером</returns>
    public static IServiceCollection AddNatsConsumer(this IServiceCollection services)
    {
        services.AddOptions<NatsConsumerOptions>()
            .BindConfiguration(NatsConsumerOptions.SectionName)
            .ValidateDataAnnotations()
            .ValidateOnStart();

        services.AddHostedService<MuseumNatsConsumer>();

        return services;
    }
}