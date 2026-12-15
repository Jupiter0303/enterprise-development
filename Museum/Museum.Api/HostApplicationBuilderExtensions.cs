using Museum.Infrastructure.Nats;

namespace Museum.Api;

public static class HostApplicationBuilderExtensions
{
    public static IHostApplicationBuilder AddNatsTicketConsumer(this IHostApplicationBuilder builder)
    {
        builder.AddNatsClient("museum-nats", options => options with { RetryOnInitialConnect = true });
        builder.Services.AddNatsConsumer();

        return builder;
    }
}