using System.ComponentModel.DataAnnotations;

namespace Museum.Generator.Nats;

public class NatsProducerOptions
{
    public const string SectionName = "Nats";

    [Required(AllowEmptyStrings = false)]
    public string StreamName { get; init; } = "museum";

    [Required(AllowEmptyStrings = false)]
    public string SubjectName { get; init; } = "museum.tickets";
}