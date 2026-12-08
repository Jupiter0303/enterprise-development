using Microsoft.EntityFrameworkCore;
using Museum.Domain;

namespace Museum.Infrastructure.EfCore.Repositories;

/// <summary>
/// Репозиторий аналитики на основе хранилища в бд
/// </summary>
/// <param name="context">контекст бд</param>
public class EfCoreAnalyticsRepository(MuseumDbContext context) : IAnalyticsRepository
{
    /// <summary>
    /// Получить топ-5 выставок по количеству уникальных посетителей
    /// </summary>
    /// <returns>Список выставок с количеством уникальных посетителей</returns>
    public async Task<IList<ExhibitionVisits>> GetTopExhibitions()
    {
        var result = await context.Exhibitions
            .AsNoTracking()
            .Select(exh => new
            {
                Exhibition = exh,
                VisitorCount = context.Tickets
                .Where(t => t.Excursion.Exhibitions.Any(e => e.Id == exh.Id))
                .Select(t => t.Visitor.Id)
                .Distinct()
                .Count()
            })
            .OrderByDescending(x => x.VisitorCount)
            .ThenBy(x => x.Exhibition.Id)
            .Take(5)
            .ToListAsync();

        return result.Select(x => new ExhibitionVisits(x.Exhibition, x.VisitorCount)).ToList();
    }

    /// <summary>
    /// Получить экскурсии с минимальным количеством посетителей
    /// </summary>
    /// <returns>Список экскурсий с минимальным количеством посетителей</returns>
    public async Task<IList<ExcursionVisits>> GetExcursionsWithMinVisitors()
    {
        var counts = context
            .Excursions
            .AsNoTracking()
            .Select(exc => new
            {
                Excursion = exc,
                VisitorCount = context.Tickets
                .Where(t => t.Excursion.Id == exc.Id)
                .Select(t => t.Visitor.Id)
                .Distinct()
                .Count()
            });

        var min = await counts
            .OrderBy(x => x.VisitorCount)
            .Select(x => (int?)x.VisitorCount)
            .FirstOrDefaultAsync();

        if (min is null)
            return [];

        var minCount = min.Value;
        var ids = await counts
            .Where(x => x.VisitorCount == minCount)
            .Select(x => x.Excursion.Id)
            .ToListAsync();

        var excursions = await context.Excursions
            .Include(exc => exc.Exhibitions)
            .Where(exc => ids.Contains(exc.Id))
            .OrderBy(exc => exc.Id)
            .ToListAsync();

        return excursions

                    .Select(e => new ExcursionVisits(e, minCount))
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
        // для каждоый эскурсии периода: кол-во уникальных посетителей,
        // сумма билетов, день проведения
        var perExcursion = await context.Tickets
            .AsNoTracking()
            .Where(t => t.Excursion.StartsAt >= from && t.Excursion.StartsAt < to)
            .GroupBy(t => new { t.Excursion.Id, t.Excursion.StartsAt })
            .Select(g => new
            {
                ExcursionId = g.Key.Id,
                g.Key.StartsAt,
                Visitors = g.Select(t => t.Visitor.Id).Distinct().Count(),
                Price = g.Sum(t => t.Price)
            })
            .ToListAsync();

        var excursionIds = perExcursion.Select(x => x.ExcursionId).ToList();

        // набор пар: id экскурсии - тема
        var excursionUniqThemes = await context.Excursions
            .AsNoTracking()
            .Where(exc => excursionIds.Contains(exc.Id))
            .SelectMany(exc => exc.Exhibitions.Select(x => new { ExcursionId = exc.Id, x.Theme }))
            .Distinct()
            .ToListAsync();

        // объединение тем выставок по id экскурсии
        var themesByExcursion = excursionUniqThemes.ToLookup(x => x.ExcursionId, x => x.Theme);

        // дальше дорабатываем данные которые удалось запросить у бд
        // но зато не запрашиваем все исходные
        return perExcursion
            .SelectMany(x =>
            {
                var themes = themesByExcursion[x.ExcursionId].ToList();
                var priceShare = themes.Count > 0 ? x.Price / themes.Count : 0;

                return themes.Select(theme => new
                {
                    Theme = theme,
                    Date = DateOnly.FromDateTime(x.StartsAt),
                    x.Visitors,
                    Price = priceShare
                });
            })
            .GroupBy(g => new { g.Theme, g.Date })
            .Select(ThemeDateGroup => new
            {
                ThemeDateGroup.Key.Theme,
                Visitors = ThemeDateGroup.Sum(x => x.Visitors),
                Price = ThemeDateGroup.Sum(x => x.Price)
            })
            .GroupBy(d => d.Theme)
            .Select(themeGroup => new ThemeStatistics(
                themeGroup.Key,
                themeGroup.Sum(d => d.Visitors),
                Math.Round(themeGroup.Sum(d => d.Price), 2),
                themeGroup.Min(d => d.Visitors),
                themeGroup.Max(d => d.Visitors),
                themeGroup.Average(d => d.Visitors)
            ))
            .OrderBy(s => s.Theme.ToString())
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
        var from = startDate.ToDateTime(TimeOnly.MinValue);
        var to = endDate.AddDays(1).ToDateTime(TimeOnly.MinValue);

        return await context.Excursions
            .AsNoTracking()
            .Include(exc => exc.Exhibitions)
            .Where(exc => exc.Exhibitions.Any(exh => exh.HallNumber == hallNumber)
                       && exc.StartsAt >= from
                       && exc.StartsAt < to)
            .OrderBy(exc => exc.Id)
            .ToListAsync();
    }

    /// <summary>
    /// Получить список уникальных посетителей экскурсии
    /// </summary>
    /// <param name="excursionId">id экскурсии</param>
    /// <returns>Список посетителей</returns>
    public async Task<IList<Visitor>> GetVisitorsByExcursion(int excursionId)
    {
        return await context.Visitors
            .AsNoTracking()
            .Where(v => context.Tickets.Any(t => t.Visitor.Id == v.Id && t.Excursion.Id == excursionId))
            .OrderBy(v => v.LastName)
            .ThenBy(v => v.FirstName)
            .ThenBy(v => v.Id)
            .ToListAsync();
    }
}