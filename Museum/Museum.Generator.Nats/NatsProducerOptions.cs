using System.ComponentModel.DataAnnotations;

namespace Museum.Generator.Nats;

/// <summary>
/// Настройки продюсера NATS
/// </summary>
public class NatsProducerOptions
{
    /// <summary>
    /// Имя секции конфигурации NATS
    /// </summary>
    public const string SectionName = "Nats";

    /// <summary>
    /// Имя стрима сообщений
    /// </summary>
    [Required(AllowEmptyStrings = false)]
    public string StreamName { get; init; } = "museum";

    /// <summary>
    /// Имя сабджекта для отправки
    /// </summary>
    [Required(AllowEmptyStrings = false)]
    public string SubjectName { get; init; } = "museum.tickets";
}