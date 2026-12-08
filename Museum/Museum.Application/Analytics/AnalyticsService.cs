using Microsoft.Extensions.Logging;
using Museum.Application.Contracts.Analytics;
using Museum.Application.Contracts.Excursions;
using Museum.Application.Contracts.Visitors;
using Museum.Application.Mapping;
using Museum.Domain;

namespace Museum.Application.Analytics;

/// <summary>
/// Сервис для работы с аналитически запросами
/// </summary>
/// <param name="analyticsRepository">Репозиторий аналитики</param>
/// <param name="logger">Логгер</param>
public class AnalyticsService(
    IAnalyticsRepository analyticsRepository,
    ILogger<AnalyticsService> logger) : IAnalyticsService
{
    /// <summary>
    /// Получить топ 5 выставок по количеству уникальных посетителей
    /// </summary>
    /// <returns>Список выставок с количеством уникальных посетителей</returns>
    public async Task<IList<ExhibitionVisitsDto>> GetTopExhibitions()
    {
        logger.LogInformation("Аналитика: топ 5 выставок по уникальным посетителям");

        var topFiveExhibitions = await analyticsRepository.GetTopExhibitions();

        return topFiveExhibitions.Select(x => new ExhibitionVisitsDto(x.Exhibition.ToDto(), x.VisitorCount)).ToList();
    }

    /// <summary>
    /// Получить экскурсии с минимальным количеством посетителей, включая те,
    /// на которые не взяли ни одного билета
    /// </summary>
    /// <returns>Список экскурсий с минимальным количеством посетителей</returns>
    public async Task<IList<ExcursionVisitsDto>> GetExcursionsWithMinVisitors()
    {
        logger.LogInformation("Аналитика: экскурсии с минимальным количеством уникальных посетителей");

        var excursionsMinVisitors = await analyticsRepository.GetExcursionsWithMinVisitors();

        return excursionsMinVisitors.Select(x => new ExcursionVisitsDto(x.Excursion.ToDto(), x.VisitorCount)).ToList();
    }

    /// <summary>
    /// Получить статистику посещаемости по темам выставок за указанный период
    /// </summary>
    /// <param name="startDate">Дата начала периода</param>
    /// <param name="endDate">Дата окончания периода</param>
    /// <returns>Список статистик по темам выставок</returns>
    public async Task<IList<ThemeStatisticsDto>> GetThemeStatistics(DateOnly startDate, DateOnly endDate)
    {
        logger.LogInformation("Аналитика: статистика по темам выставок за период {StartDate} - {EndDate}", startDate, endDate);

        var themeStatistics = await analyticsRepository.GetThemeStatistics(startDate, endDate);

        return themeStatistics.Select(x => new ThemeStatisticsDto(
            x.Theme,
            x.TotalVisitors,
            x.TotalPrice,
            x.MinVisitorsPerDay,
            x.MaxVisitorsPerDay,
            x.AverageVisitorsPerDay
            )).ToList();
    }

    /// <summary>
    /// Получить список экскурсий в указанном зале за указанный период
    /// </summary>
    /// <param name="hallNumber">Номер зала</param>
    /// <param name="startDate">Дата начала периода</param>
    /// <param name="endDate">Дата окончания периода</param>
    /// <returns>Список экскурсий в указанном зале за указанный период</returns>
    public async Task<IList<ExcursionDto>> GetExcursionsInHall(int hallNumber, DateOnly startDate, DateOnly endDate)
    {
        logger.LogInformation("Аналитика: экскурсии в зале {HallNumber} за период {StartDate} - {EndDate}",
            hallNumber,
            startDate,
            endDate);

        var excursions = await analyticsRepository.GetExcursionsInHall(hallNumber, startDate, endDate);

        return excursions.Select(exc => exc.ToDto()).ToList();
    }

    /// <summary>
    /// Получить список посетителей, которые посетили указанную экскурсию
    /// </summary>
    /// <param name="excursionId">ID экскурсии</param>
    /// <returns>Список посетителей, которые посетили указанную экскурсию</returns>
    public async Task<IList<VisitorDto>> GetVisitorsByExcursion(int excursionId)
    {
        logger.LogInformation("Аналитика: уникальные посетители экскурсии {ExcursionId}", excursionId);

        var visitors = await analyticsRepository.GetVisitorsByExcursion(excursionId);

        return visitors.Select(v => v.ToDto()).ToList();
    }
}