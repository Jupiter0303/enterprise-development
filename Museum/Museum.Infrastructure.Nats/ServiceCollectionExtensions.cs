using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Museum.Infrastructure.Nats;

public static class ServiceCollectionExtensions
{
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