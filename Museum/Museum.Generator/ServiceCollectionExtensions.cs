using Microsoft.Extensions.DependencyInjection;
using Museum.Generator.Services;

namespace Museum.Generator;

/// <summary>
/// Расширения для регистрации сервисов генератора в DI-контейнере
/// </summary>
public static class ServiceCollectionExtensions
{
    /// <summary>
    /// Зарегистрировать настройки, генератор, 
    /// отправителя и фоновый сервис генерации
    /// </summary>
    /// <typeparam name="TProducer">Реализация IProducerService для отправки в брокер</typeparam>
    /// <param name="services">Коллекция сервисов</param>
    /// <returns>Коллекция сервисов с зарегистрированным генератором</returns>
    public static IServiceCollection AddGeneratorServices<TProducer>(this IServiceCollection services)
        where TProducer : class, IProducerService
    {
        services.AddOptions<GeneratorOptions>()
            .BindConfiguration(GeneratorOptions.SectionName)
            .ValidateDataAnnotations()
            .ValidateOnStart();


        services.AddSingleton<IProducerService, TProducer>();
        services.AddSingleton<TicketGenerator>();
        services.AddHostedService<TicketGeneratorService>();

        return services;
    }
}