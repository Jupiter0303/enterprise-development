using Microsoft.EntityFrameworkCore;
using Museum.Domain;

namespace Museum.Infrastructure.EfCore.Repositories;

public class EfCoreAnalyticsRepository(MuseumDbContext context) : IAnalyticsRepository
{
    public async Task<IList<(Exhibition Exhibition, int VisitorCount)>> GetTopExhibitions()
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

        return result.Select(x => (x.Exhibition, x.VisitorCount)).ToList();
    }

}
