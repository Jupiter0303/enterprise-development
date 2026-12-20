using System.ComponentModel.DataAnnotations;
using Museum.Application.Contracts.Visitors;

namespace Museum.Client.Models;

/// <summary>
/// Модель формы редактирования посетителя
/// </summary>
public sealed class VisitorFormModel : IValidatableObject
{
    /// <summary>
    /// Фамилия
    /// </summary>
    [Required(ErrorMessage = "Укажите фамилию"), StringLength(100)]
    public string LastName { get; set; } = "";

    /// <summary>
    /// Имя
    /// </summary>
    [Required(ErrorMessage = "Укажите имя"), StringLength(100)]
    public string FirstName { get; set; } = "";

    /// <summary>
    /// Отчество
    /// </summary>
    [StringLength(100)]
    public string? MiddleName { get; set; }

    /// <summary>
    /// Дата рождения
    /// </summary>
    public DateOnly Birthday { get; set; } = new(2000, 1, 1);

    /// <summary>
    /// Номер телефона
    /// </summary>
    [StringLength(30, ErrorMessage = "Телефон слишком длинный")]
    public string? PhoneNumber { get; set; }

    /// <inheritdoc/>
    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (Birthday < new DateOnly(1900, 1, 1) || Birthday > DateOnly.FromDateTime(DateTime.Today))
        {
            yield return new ValidationResult(
                "Дата рождения должна быть между 1900 годом и сегодняшним днём",
                [nameof(Birthday)]);
        }
    }

    /// <summary>
    /// Создать модель формы из существующего посетителя
    /// </summary>
    /// <param name="visitor">Посетитель</param>
    public static VisitorFormModel From(VisitorDto visitor) => new()
    {
        LastName = visitor.LastName,
        FirstName = visitor.FirstName,
        MiddleName = visitor.MiddleName,
        Birthday = visitor.Birthday,
        PhoneNumber = visitor.PhoneNumber
    };

    /// <summary>
    /// Преобразовать модель формы в dto для отправки на сервер
    /// пустые необязательные поля становятся null
    /// </summary>
    public VisitorCreateUpdateDto ToDto() => new()
    {
        LastName = LastName.Trim(),
        FirstName = FirstName.Trim(),
        MiddleName = string.IsNullOrWhiteSpace(MiddleName) ? null : MiddleName.Trim(),
        Birthday = Birthday,
        PhoneNumber = string.IsNullOrWhiteSpace(PhoneNumber) ? null : PhoneNumber.Trim()
    };
}