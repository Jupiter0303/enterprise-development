using System.ComponentModel.DataAnnotations;
using Museum.Application.Contracts.Tickets;
using Museum.Shared.Enums;

namespace Museum.Client.Models;

/// <summary>
/// Модель формы редактирования билета
/// </summary>
public sealed class TicketFormModel
{
    /// <summary>
    /// id экскурсии
    /// </summary>
    [Range(1, int.MaxValue, ErrorMessage = "Выберите экскурсию")]
    public int ExcursionId { get; set; }

    /// <summary>
    /// id посетителя
    /// </summary>
    [Range(1, int.MaxValue, ErrorMessage = "Выберите посетителя")]
    public int VisitorId { get; set; }

    /// <summary>
    /// Тип билета
    /// </summary>
    public TicketType Type { get; set; } = TicketType.Adult;

    /// <summary>
    /// Цена билета
    /// </summary>
    [Range(0, 10000, ErrorMessage = "Цена должна быть между 0 и 10000")]
    public decimal Price { get; set; }

    /// <summary>
    /// Создать модель формы из существующего билета
    /// </summary>
    /// <param name="ticket">Билет</param>
    public static TicketFormModel From(TicketDto ticket) => new()
    {
        ExcursionId = ticket.Excursion.Id,
        VisitorId = ticket.Visitor.Id,
        Type = ticket.Type,
        Price = ticket.Price
    };

    /// <summary>
    /// Преобразовать модель формы в dto для отправки на сервер
    /// </summary>
    public TicketCreateUpdateDto ToDto() => new()
    {
        ExcursionId = ExcursionId,
        VisitorId = VisitorId,
        Type = Type,
        Price = Price
    };
}