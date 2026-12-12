using Microsoft.Extensions.DependencyInjection;
using Museum.Generator.Services;

namespace Museum.Generator;

public static class ServiceCollectionExtensions
{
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