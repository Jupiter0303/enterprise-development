using Museum.Shared.Enums;

namespace Museum.Domain;

/// <summary>
/// Рекорд для описания объектов статистики по темам
/// </summary>
/// <param name="Theme">Тема</param>
/// <param name="TotalVisitors">Суммарное кол-во посетителей</param>
/// <param name="TotalPrice">Сумма денег</param>
/// <param name="MinVisitorsPerDay">Минимальное кол-во посетителей за день</param>
/// <param name="MaxVisitorsPerDay">Максимальное кол-во посетителей за день</param>
/// <param name="AverageVisitorsPerDay">Среднее кол-во посетителей за день</param>
public record ThemeStatistics(
    ExhibitionTheme Theme,
    int TotalVisitors,
    decimal TotalPrice,
    int MinVisitorsPerDay,
    int MaxVisitorsPerDay,
    double AverageVisitorsPerDay);

/// <summary>
/// Рекорд для описания пар: Экскурсия - Кол-во ее посетителей
/// </summary>
/// <param name="Excursion">Экскурсия</param>
/// <param name="VisitorCount">Кол-во посетителей</param>
public record ExcursionVisits(Excursion Excursion, int VisitorCount);

/// <summary>
/// Рекорд для описания пар: Выставка - Кол-во ее посетителей
/// </summary>
/// <param name="Exhibition">Выставка</param>
/// <param name="VisitorCount">Кол-во посетителей</param>
public record ExhibitionVisits(Exhibition Exhibition, int VisitorCount);

/// <summary>
/// Интерфейс репозитория для получения аналитических данных о посещаемости музея
/// </summary>
public interface IAnalyticsRepository
{
    /// <summary>
    /// Получить топ-5 выставок по количеству уникальных посетителей
    /// </summary>
    /// <returns>Список выставок с количеством уникальных посетителей</returns>
    public Task<IList<ExhibitionVisits>> GetTopExhibitions();

    /// <summary>
    /// Получить экскурсии с минимальным количеством посетителей
    /// </summary>
    /// <returns>Список экскурсий с минимальным количеством посетителей</returns>
    public Task<IList<ExcursionVisits>> GetExcursionsWithMinVisitors();

    /// <summary>
    /// Получить статистику посещаемости и выручки выставок по темам за определенный период времени
    /// </summary>
    /// <param name="startDate">Начальная дата</param>
    /// <param name="endDate">Конечная дата</param>
    /// <returns>Список статистик по темам</returns>
    public Task<IList<ThemeStatistics>> GetThemeStatistics(DateOnly startDate, DateOnly endDate);

    /// <summary>
    /// Получить экскурсии в указанном зале за указанный период времени
    /// </summary>
    /// <param name="hallNumber">Номер зала</param>
    /// <param name="startDate">Начальная дата</param>
    /// <param name="endDate">Конечная дата</param>
    /// <returns>список экскурсий</returns>
    public Task<IList<Excursion>> GetExcursionsInHall(int hallNumber, DateOnly startDate, DateOnly endDate);

    /// <summary>
    /// Получить список уникальных посетителей экскурсии
    /// </summary>
    /// <param name="excursionId">id экскурсии</param>
    /// <returns>Список посетителей</returns>
    public Task<IList<Visitor>> GetVisitorsByExcursion(int excursionId);
}