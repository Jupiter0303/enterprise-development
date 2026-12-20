using System.ComponentModel.DataAnnotations;
using Museum.Application.Contracts.Tickets;
using Museum.Shared.Enums;

namespace Museum.Client.Models;

public sealed class TicketFormModel
{
    [Range(1, int.MaxValue, ErrorMessage = "Выберите экскурсию")]
    public int ExcursionId { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Выберите посетителя")]
    public int VisitorId { get; set; }

    public TicketType Type { get; set; } = TicketType.Adult;

    [Range(0, 10000, ErrorMessage = "Цена должна быть между 0 и 10000")]
    public decimal Price { get; set; }

    public static TicketFormModel From(TicketDto ticket) => new()
    {
        ExcursionId = ticket.Excursion.Id,
        VisitorId = ticket.Visitor.Id,
        Type = ticket.Type,
        Price = ticket.Price
    };

    public TicketCreateUpdateDto ToDto() => new()
    {
        ExcursionId = ExcursionId,
        VisitorId = VisitorId,
        Type = Type,
        Price = Price
    };
}