using StarWarsStats.ConsoleApp.Services;
using StarWarsStats.ConsoleApp.Statistics;

const string apiUrl = "https://swapi.py4e.com/api/people/?format=json";

using var httpClient = new HttpClient
{
    Timeout = TimeSpan.FromSeconds(30)
};

var peopleService = new SwapiPeopleService(httpClient);

try
{
    Console.WriteLine("Star Wars Character Statistics\n");
    Console.WriteLine("Fetching characters from SWAPI...\n");

    var people = await peopleService.GetAllPeopleAsync(apiUrl);
    var statistics = CharacterStatisticsCalculator.Calculate(people);

    Console.WriteLine($"Characters fetched: {people.Count}");
    Console.WriteLine($"Characters with valid height: {statistics.ValidHeightCount}");
    Console.WriteLine($"Characters with valid weight: {statistics.ValidWeightCount}\n");

    Console.WriteLine("---------------- Statistics ----------------");
    Console.WriteLine($"Average Height:          {Format(statistics.AverageHeight)} cm");
    Console.WriteLine($"Average Weight:          {Format(statistics.AverageWeight)} kg");
    Console.WriteLine($"95th Percentile Height: {Format(statistics.Height95thPercentile)} cm");
    Console.WriteLine($"95th Percentile Weight: {Format(statistics.Weight95thPercentile)} kg");
    Console.WriteLine("--------------------------------------------");
}
catch (HttpRequestException ex)
{
    Console.Error.WriteLine($"API request failed: {ex.Message}");
    Environment.ExitCode = 1;
}
catch (TaskCanceledException ex)
{
    Console.Error.WriteLine($"The API request timed out or was cancelled: {ex.Message}");
    Environment.ExitCode = 1;
}
catch (Exception ex)
{
    Console.Error.WriteLine($"Unexpected error: {ex.Message}");
    Environment.ExitCode = 1;
}

static string Format(decimal? value) => value.HasValue
    ? value.Value.ToString("N2", System.Globalization.CultureInfo.InvariantCulture)
    : "N/A";
