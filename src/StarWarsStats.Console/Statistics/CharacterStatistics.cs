namespace StarWarsStats.ConsoleApp.Statistics;

public sealed record CharacterStatistics(
    decimal? AverageHeight,
    decimal? AverageWeight,
    decimal? Height95thPercentile,
    decimal? Weight95thPercentile,
    int ValidHeightCount,
    int ValidWeightCount);
