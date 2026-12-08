using Museum.Domain;

namespace Museum.Infrastructure.InMemory;

/// <summary>
/// Репозиторий аналитики на основе хранилища в опреативкой памяти
/// </summary>
/// <param name="ticketRepository">Репозиторий билетов</param>
/// <param name="excursionRepository">Репозиторий экскурсий</param>
public class InMemoryAnalyticsRepository(
    IRepository<Ticket> ticketRepository,
    IRepository<Excursion> excursionRepository) : IAnalyticsRepository
{
    /// <summary>
    /// Получить топ-5 выставок по количеству уникальных посетителей
    /// </summary>
    /// <returns>Список выставок с количеством уникальных посетителей</returns>
    public async Task<IList<ExhibitionVisits>> GetTopExhibitions()
    {
        var tickets = await ticketRepository.ReadAll();
        return tickets
            .SelectMany(t => t.Excursion.Exhibitions.Select(ex => new { Exhibition = ex, VisitorId = t.Visitor.Id }))
            .DistinctBy(x => new { x.Exhibition.Id, x.VisitorId })
            .GroupBy(x => x.Exhibition.Id)
            .OrderByDescending(g => g.Count())
            .ThenBy(g => g.Key)
            .Take(5)
            .Select(g => new ExhibitionVisits(g.First().Exhibition, g.Count()))
            .ToList();
    }

    /// <summary>
    /// Получить экскурсии с минимальным количеством посетителей
    /// </summary>
    /// <returns>Список экскурсий с минимальным количеством посетителей</returns>
    public async Task<IList<ExcursionVisits>> GetExcursionsWithMinVisitors()
    {
        var tickets = await ticketRepository.ReadAll();
        var excursions = await excursionRepository.ReadAll();

        var query = tickets
            .Select(t => new { t.Excursion, VisitorId = t.Visitor.Id })
            .DistinctBy(x => new { ExcursionId = x.Excursion.Id, VisitorId = x.VisitorId })
            .GroupBy(x => x.Excursion.Id)
            .Select(g => new { g.First().Excursion, VisitCount = g.Count() })
            .Concat(
            excursions.Select(ex => new { Excursion = ex, VisitCount = 0 })
            )
            .DistinctBy(x => x.Excursion.Id)
            .ToList();

        if (!query.Any())
            return [];

        var minVisitors = query.Min(x => x.VisitCount);

        return query
            .Where(x => x.VisitCount == minVisitors)
            .OrderBy(x => x.Excursion.Id)
            .Select(x => new ExcursionVisits(x.Excursion, x.VisitCount))
            .ToList();
    }

    /// <summary>
    /// Получить статистику посещаемости
    /// и выручки выставок по темам и за определенный
    /// период времени
    /// </summary>
    /// <param name="startDate">Начальная дата</param>
    /// <param name="endDate">Конечная дата</param>
    /// <returns>Список статистик по темам</returns>
    public async Task<IList<ThemeStatistics>> GetThemeStatistics(DateOnly startDate, DateOnly endDate)
    {
        var from = startDate.ToDateTime(TimeOnly.MinValue);
        var to = endDate.AddDays(1).ToDateTime(TimeOnly.MinValue);

        var tickets = await ticketRepository.ReadAll();

        return tickets
            .Where(t => t.Excursion.StartsAt >= from && t.Excursion.StartsAt < to)
            .GroupBy(t => DateOnly.FromDateTime(t.Excursion.StartsAt))
            .SelectMany(dateGroup => dateGroup
                .DistinctBy(t => new { VisitorId = t.Visitor.Id, ExcursionId = t.Excursion.Id })
                .GroupBy(t => t.Excursion.Id)
                .SelectMany(excursionGroup =>
                {
                    var excursion = excursionGroup.First().Excursion;
                    var uniqueThemes = excursion.Exhibitions
                    .Select(exh => exh.Theme)
                    .Distinct()
                    .ToList();
                    var totalExcursionPrice = excursionGroup.Sum(ex => ex.Price);
                    var priceShare = uniqueThemes.Count > 0
                    ? totalExcursionPrice / uniqueThemes.Count
                    : 0;

                    return uniqueThemes.Select(theme => new
                    {
                        Theme = theme,
                        VisitorCount = excursionGroup.Count(),
                        Price = priceShare
                    });
                })
                .GroupBy(x => x.Theme)
                .Select(themeGroup => new
                {
                    Theme = themeGroup.Key,
                    DailyVisitors = themeGroup.Sum(x => x.VisitorCount),
                    DailyPrice = themeGroup.Sum(x => x.Price)
                })
            )
            .GroupBy(x => x.Theme)
            .Select(themeGroup => new ThemeStatistics(
                themeGroup.Key,
                themeGroup.Sum(x => x.DailyVisitors),
                Math.Round(themeGroup.Sum(x => x.DailyPrice), 2),
                themeGroup.Min(x => x.DailyVisitors),
                themeGroup.Max(x => x.DailyVisitors),
                themeGroup.Average(x => x.DailyVisitors)
            ))
            .OrderBy(t => t.Theme.ToString())
            .ToList();
    }

    /// <summary>
    /// Получить экскурсии в указанном зале за указанный период времени
    /// </summary>
    /// <param name="hallNumber">Номер зала</param>
    /// <param name="startDate">Начальная дата</param>
    /// <param name="endDate">Конечная дата</param>
    /// <returns>Список экскурсий в указанном зале</returns>
    public async Task<IList<Excursion>> GetExcursionsInHall(int hallNumber, DateOnly startDate, DateOnly endDate)
    {
        var excursions = await excursionRepository.ReadAll();

        var from = startDate.ToDateTime(TimeOnly.MinValue);
        var to = endDate.AddDays(1).ToDateTime(TimeOnly.MinValue);
        return excursions
            .Where(exc => exc.Exhibitions.Any(exh => exh.HallNumber == hallNumber)
                       && exc.StartsAt >= from
                       && exc.StartsAt < to)
            .OrderBy(exc => exc.Id)
            .ToList();
    }

    /// <summary>
    /// Получить список уникальных посетителей экскурсии
    /// </summary>
    /// <param name="excursionId">id экскурсии</param>
    /// <returns>Список посетителей</returns>
    public async Task<IList<Visitor>> GetVisitorsByExcursion(int excursionId)
    {
        var tickets = await ticketRepository.ReadAll();

        return tickets
            .Where(t => t.Excursion.Id == excursionId)
            .DistinctBy(t => t.Visitor.Id)
            .Select(t => t.Visitor)
            .OrderBy(v => v.LastName)
            .ThenBy(v => v.FirstName)
            .ThenBy(v => v.Id)
            .ToList();
    }
}