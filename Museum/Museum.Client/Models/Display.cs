using Museum.Application.Contracts.Excursions;
using Museum.Application.Contracts.Visitors;
using Museum.Shared.Enums;

namespace Museum.Client.Models;

/// <summary>
/// Вспомогательные методы отображения значений на русском языке
/// </summary>
public static class Display
{
    /// <summary>
    /// Название тематики выставки
    /// </summary>
    /// <param name="theme">Тематика</param>
    public static string Theme(ExhibitionTheme theme) => theme switch
    {
        ExhibitionTheme.Art => "Искусство",
        ExhibitionTheme.History => "История",
        ExhibitionTheme.Science => "Наука",
        ExhibitionTheme.Natural => "Природа",
        _ => theme.ToString()
    };

    /// <summary>
    /// Название типа билета
    /// </summary>
    /// <param name="type">Тип билета</param>
    public static string TicketType(TicketType type) => type switch
    {
        Shared.Enums.TicketType.Adult => "Взрослый",
        Shared.Enums.TicketType.Discounted => "Льготный",
        _ => type.ToString()
    };

    /// <summary>
    /// фио посетителя, пустые части пропускаются
    /// </summary>
    /// <param name="visitor">Посетитель</param>
    public static string FullName(VisitorDto visitor) =>
        string.Join(' ', new[] { visitor.LastName, visitor.FirstName, visitor.MiddleName }
            .Where(part => !string.IsNullOrWhiteSpace(part)));

    /// <summary>
    /// Подпись экскурсии: номер и дата начала
    /// </summary>
    /// <param name="excursion">Экскурсия</param>
    public static string Excursion(ExcursionDto excursion) =>
        $"№{excursion.Id} · {excursion.StartsAt:dd.MM.yyyy HH:mm}";
}