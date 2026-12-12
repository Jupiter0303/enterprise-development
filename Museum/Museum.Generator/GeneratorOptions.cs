using System.ComponentModel.DataAnnotations;

namespace Museum.Generator;

public class GeneratorOptions
{
    public const string SectionName = "Generator";

    [Range(1, 10_000)]
    public int BatchSize { get; init; } = 10;

    [Range(1, int.MaxValue)]
    public int PayLoadItems { get; init; } = 100;

    [Range(0, 3600)]
    public int WaitSeconds { get; init; } = 5;

    [Range(1, int.MaxValue)]
    public int MaxExcursionId { get; init; } = 11;

    [Range(1, int.MaxValue)]
    public int MaxVisitorId { get; init; } = 12;
}