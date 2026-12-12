using Museum.Generator;
using Museum.Generator.Nats;
using System;
using System.Collections.Generic;
using System.Text;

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