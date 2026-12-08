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
}
