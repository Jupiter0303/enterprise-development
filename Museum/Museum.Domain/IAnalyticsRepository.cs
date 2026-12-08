using Museum.Shared.Enums;

namespace Museum.Domain;

public record ThemeStatisticData(
    ExhibitionTheme Theme,
    int TotalVisitors,
    decimal TotalPrice,
    int MinVisitorsPerDay,
    int MaxVisitorsPerDay,
    double AverageVisitorsPerDay);

public interface IAnalyticsRepository
{
    public Task<IList<(Exhibition Exhibition, int VisitorCount)>> GetTopExhibitions();

    public Task<IList<(Excursion Excursion, int VisitorCount)>> GetExcursionsWithMinVisitors();

    public Task<IList<ThemeStatisticData>> GetThemeStatistics(DateOnly startDate, DateOnly endDate);

    public Task<IList<Excursion>> GetExcursionsInHall(int hallNumber, DateOnly startDate, DateOnly endDate);

    public Task<IList<Visitor>> GetVisitorsByExcursion(int excursionId);
}