using System.ComponentModel.DataAnnotations;

namespace Museum.Generator;

/// <summary>
/// Параметры генерации и отправки билетов
/// </summary>
public class GeneratorOptions
{
    /// <summary>
    /// Имя секции конфигурации генератора
    /// </summary>
    public const string SectionName = "Generator";

    /// <summary>
    /// Максимальное количество билетов в одном пакете
    /// </summary>
    [Range(1, 10_000)]
    public int BatchSize { get; init; } = 10;

    /// <summary>
    /// Общее количество билетов для отправки
    /// </summary>
    [Range(1, int.MaxValue)]
    public int PayLoadItems { get; init; } = 100;

    /// <summary>
    /// Пауза между отправками пакетов в секундах
    /// </summary>
    [Range(0, 3600)]
    public int WaitSeconds { get; init; } = 5;

    /// <summary>
    /// Максимальный id экскурсии
    /// </summary>
    [Range(1, int.MaxValue)]
    public int MaxExcursionId { get; init; } = 11;

    /// <summary>
    /// Максимальный id посетителя
    /// </summary>
    [Range(1, int.MaxValue)]
    public int MaxVisitorId { get; init; } = 12;
}