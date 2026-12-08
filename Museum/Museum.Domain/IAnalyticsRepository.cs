using Museum.Shared.Enums;

namespace Museum.Domain;

public record ThemeStatistics(
    ExhibitionTheme Theme,
    int TotalVisitors,
    decimal TotalPrice,
    int MinVisitorsPerDay,
    int MaxVisitorsPerDay,
    double AverageVisitorsPerDay);

public record ExcursionVisits(Excursion Excursion, int VisitorCount);

public record ExhibitionVisits(Exhibition Exhibition, int VisitorCount);

public interface IAnalyticsRepository
{
    public Task<IList<ExhibitionVisits>> GetTopExhibitions();

    public Task<IList<ExcursionVisits>> GetExcursionsWithMinVisitors();

    public Task<IList<ThemeStatistics>> GetThemeStatistics(DateOnly startDate, DateOnly endDate);

    public Task<IList<Excursion>> GetExcursionsInHall(int hallNumber, DateOnly startDate, DateOnly endDate);

    public Task<IList<Visitor>> GetVisitorsByExcursion(int excursionId);
}