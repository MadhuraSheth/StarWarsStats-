using System.Globalization;
using StarWarsStats.ConsoleApp.Models;

namespace StarWarsStats.ConsoleApp.Statistics;

public sealed class CharacterStatisticsCalculator
{
    public static CharacterStatistics Calculate(IReadOnlyCollection<SwapiPerson> people)
    {
        ArgumentNullException.ThrowIfNull(people);

        var heights = people
            .Select(person => ParseMeasurement(person.Height))
            .Where(value => value.HasValue)
            .Select(value => value!.Value)
            .ToList();

        var weights = people
            .Select(person => ParseMeasurement(person.Mass))
            .Where(value => value.HasValue)
            .Select(value => value!.Value)
            .ToList();

        return new CharacterStatistics(
            Average(heights),
            Average(weights),
            Percentile(heights, 0.95m),
            Percentile(weights, 0.95m),
            heights.Count,
            weights.Count);
    }

    // Accepts values such as "172", "1,567", "72.5", "unknown" or "n/a".
    // Invalid / missing values are excluded from calculations.
    private static decimal? ParseMeasurement(string? input)
    {
        if (string.IsNullOrWhiteSpace(input))
            return null;

        var cleaned = input.Trim();

        if (cleaned.Equals("unknown", StringComparison.OrdinalIgnoreCase)
            || cleaned.Equals("none", StringComparison.OrdinalIgnoreCase)
            || cleaned.Equals("n/a", StringComparison.OrdinalIgnoreCase)
            || cleaned.Equals("null", StringComparison.OrdinalIgnoreCase))
        {
            return null;
        }

        // NumberStyles.Number supports thousands separators and decimal points.
        return decimal.TryParse(
            cleaned,
            NumberStyles.Number,
            CultureInfo.InvariantCulture,
            out var value)
            ? value
            : null;
    }
    

    private static decimal? Average(List<decimal> values)
    {
        if (values.Count == 0)
            return null;

        return Math.Round(values.Average(), 2, MidpointRounding.AwayFromZero);
    }

    // Linear interpolation percentile method:
    // index = (count - 1) * percentile; interpolate between adjacent values.
    private static decimal? Percentile(IEnumerable<decimal> source, decimal percentile)
    {
        var sorted = source.OrderBy(value => value).ToArray();

        if (sorted.Length == 0)
            return null;

        if (percentile is < 0m or > 1m)
            throw new ArgumentOutOfRangeException(nameof(percentile));

        var position = (sorted.Length - 1) * percentile;
        var lowerIndex = (int)Math.Floor(position);
        var upperIndex = (int)Math.Ceiling(position);

        if (lowerIndex == upperIndex)
            return sorted[lowerIndex];

        var fraction = position - lowerIndex;
        var result = sorted[lowerIndex] +
                     (sorted[upperIndex] - sorted[lowerIndex]) * fraction;

        return Math.Round(result, 2, MidpointRounding.AwayFromZero);
    }
}
