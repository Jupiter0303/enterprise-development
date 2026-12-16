using System.ComponentModel.DataAnnotations;

namespace Museum.Infrastructure.Nats;

/// <summary>
/// Настройки консьюмера NATS
/// </summary>
public class NatsConsumerOptions
{
    /// <summary>
    /// Имя секции конфигурации NATS
    /// </summary>
    public const string SectionName = "Nats";

    /// <summary>
    /// Имя стрима JetStream
    /// </summary>
    [Required(AllowEmptyStrings = false)]
    public string StreamName { get; init; } = "museum";

    /// <summary>
    /// Имя сабджекта для чтения
    /// </summary>
    [Required(AllowEmptyStrings = false)]
    public string SubjectName { get; init; } = "museum.tickets";

    /// <summary>
    /// Имя durable-консьюмера
    /// </summary>
    [Required(AllowEmptyStrings = false)]
    public string ConsumerName { get; init; } = "museum-tickets-receiver";

    /// <summary>
    /// Время ожидания подтверждения сообщения в секундах
    /// </summary>
    [Range(1, 3600)]
    public int AckWaitSeconds { get; init; } = 60;

    /// <summary>
    /// Задержка перед повторной доставкой в секундах
    /// </summary>
    [Range(1, 3600)]
    public int RetryDelaySeconds { get; init; } = 5;
}