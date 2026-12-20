using Museum.Application.Contracts.Excursions;
using Museum.Application.Contracts.Visitors;
using Museum.Shared.Enums;

namespace Museum.Client.Models;

public static class Display
{
    public static string Theme(ExhibitionTheme theme) => theme switch
    {
        ExhibitionTheme.Art => "Искусство",
        ExhibitionTheme.History => "История",
        ExhibitionTheme.Science => "Наука",
        ExhibitionTheme.Natural => "Природа",
        _ => theme.ToString()
    };

    public static string TicketType(TicketType type) => type switch
    {
        Shared.Enums.TicketType.Adult => "Взрослый",
        Shared.Enums.TicketType.Discounted => "Льготный",
        _ => type.ToString()
    };

    public static string FullName(VisitorDto visitor) =>
        string.Join(' ', new[] { visitor.LastName, visitor.FirstName, visitor.MiddleName }
            .Where(part => !string.IsNullOrWhiteSpace(part)));

    public static string Excursion(ExcursionDto excursion) =>
        $"№{excursion.Id} · {excursion.StartsAt:dd.MM.yyyy HH:mm}";
}