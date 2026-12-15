using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Museum.Infrastructure.Nats;

public class NatsConsumerOptions
{
    public const string SectionName = "Nats";

    [Required(AllowEmptyStrings = false)]
    public string StreamName { get; init; } = "museum";

    [Required(AllowEmptyStrings = false)]
    public string SubjectName { get; init; } = "museum.tickets";

    [Required(AllowEmptyStrings = false)]
    public string ConsumerName { get; init; } = "museum-tickets-receiver";

    [Range(1, 3600)]
    public int AckWaitSeconds { get; init; } = 60;

    [Range(1, 3600)]
    public int RetryDelaySeconds { get; init; } = 5;
}