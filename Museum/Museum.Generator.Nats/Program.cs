using Museum.Generator;
using Museum.Generator.Nats;
using System;

Console.OutputEncoding = System.Text.Encoding.UTF8;

var builder = Host.CreateApplicationBuilder();

builder.AddServiceDefaults();

builder.AddNatsClient("museum-nats",
    options => options with {RetryOnInitialConnect = true });

builder.Services.AddOptions<NatsProducerOptions>()
    .BindConfiguration(NatsProducerOptions.SectionName)
    .ValidateDataAnnotations()
    .ValidateOnStart();

builder.Services.AddGeneratorServices<MuseumNatsProducer>();

await builder.Build().RunAsync();