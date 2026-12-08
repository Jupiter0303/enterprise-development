using Microsoft.EntityFrameworkCore;
using Museum.Domain;

namespace Museum.Infrastructure.EfCore.Repositories;

public class EfCoreAnalyticsRepository(MuseumDbContext context) : IAnalyticsRepository
{
    public async Task<IList<ExhibitionVisits>> GetTopExhibitions()
    {
        var result = await context.Exhibitions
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

    public async Task<IList<ExcursionVisits>> GetExcursionsWithMinVisitors()
    {
        var counts = context.Excursions.Select(exc => new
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


    public async Task<IList<Excursion>> GetExcursionsInHall(int hallNumber, DateOnly startDate, DateOnly endDate)
    {
        var from = startDate.ToDateTime(TimeOnly.MinValue);
        var to = endDate.AddDays(1).ToDateTime(TimeOnly.MinValue);

        return await context.Excursions
            .Include(exc => exc.Exhibitions)
            .Where(exc => exc.Exhibitions.Any(exh => exh.HallNumber == hallNumber)
                       && exc.StartsAt >= from
                       && exc.StartsAt < to)
            .OrderBy(exc => exc.Id)
            .ToListAsync();
    }

    public async Task<IList<Visitor>> GetVisitorsByExcursion(int excursionId)
    {
        return await context.Visitors
            .Where(v => context.Tickets.Any(t => t.Visitor.Id == v.Id && t.Excursion.Id == excursionId))
            .OrderBy(v => v.LastName)
            .ThenBy(v => v.FirstName)
            .ThenBy(v => v.Id)
            .ToListAsync();
    }
}
