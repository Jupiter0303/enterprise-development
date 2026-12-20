using Museum.Application.Contracts.Excursions;
using System.ComponentModel.DataAnnotations;

namespace Museum.Client.Models;

public sealed class ExcursionFormModel : IValidatableObject
{
    public DateTime StartsAt { get; set; } = DateTime.Today.AddHours(10);

    [Range(1, 1440, ErrorMessage = "Длительность должна быть от 1 до 1440 минут")]
    public int DurationMinutes { get; set; } = 90;

    public List<int> ExhibitionIds { get; set; } = [];

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (ExhibitionIds.Count == 0)
        {
            yield return new ValidationResult(
                "В экскурсии должна быть хотя бы одна выставка",
                [nameof(ExhibitionIds)]);
        }
    }

    public static ExcursionFormModel From(ExcursionDto excursion) => new()
    {
        StartsAt = excursion.StartsAt,
        DurationMinutes = (int)excursion.Duration.TotalMinutes,
        ExhibitionIds = excursion.Exhibitions.Select(e => e.Id).ToList()
    };

    public ExcursionCreateUpdateDto ToDto() => new()
    {
        StartsAt = StartsAt,
        Duration = TimeSpan.FromMinutes(DurationMinutes),
        ExhibitionIds = [.. ExhibitionIds]
    };
}