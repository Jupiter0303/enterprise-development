using System.ComponentModel.DataAnnotations;
using Museum.Application.Contracts.Excursions;

namespace Museum.Client.Models;

/// <summary>
/// Модель формы редактирования экскурсии
/// </summary>
public sealed class ExcursionFormModel : IValidatableObject
{
    /// <summary>
    /// Дата и время начала
    /// </summary>
    public DateTime StartsAt { get; set; } = DateTime.Today.AddHours(10);

    /// <summary>
    /// Продолжительность в минутах
    /// </summary>
    [Range(1, 1440, ErrorMessage = "Длительность должна быть от 1 до 1440 минут")]
    public int DurationMinutes { get; set; } = 90;

    /// <summary>
    /// id выставок, включённых в экскурсию
    /// </summary>
    public List<int> ExhibitionIds { get; set; } = [];

    /// <inheritdoc/>
    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (ExhibitionIds.Count == 0)
        {
            yield return new ValidationResult(
                "В экскурсии должна быть хотя бы одна выставка",
                [nameof(ExhibitionIds)]);
        }
    }

    /// <summary>
    /// Создать модель формы из существующей экскурсии
    /// </summary>
    /// <param name="excursion">Экскурсия</param>
    public static ExcursionFormModel From(ExcursionDto excursion) => new()
    {
        StartsAt = excursion.StartsAt,
        DurationMinutes = (int)excursion.Duration.TotalMinutes,
        ExhibitionIds = excursion.Exhibitions.Select(e => e.Id).ToList()
    };

    /// <summary>
    /// Преобразовать модель формы в dto для отправки на сервер
    /// </summary>
    public ExcursionCreateUpdateDto ToDto() => new()
    {
        StartsAt = StartsAt,
        Duration = TimeSpan.FromMinutes(DurationMinutes),
        ExhibitionIds = [.. ExhibitionIds]
    };
}