using System.Net.Http.Json;
using System.Text.Json;
using StarWarsStats.ConsoleApp.Models;

namespace StarWarsStats.ConsoleApp.Services;

public sealed class SwapiPeopleService(HttpClient httpClient)
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = true
    };

    public async Task<IReadOnlyList<SwapiPerson>> GetAllPeopleAsync(
        string firstPageUrl,
        CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(firstPageUrl);

        var allPeople = new List<SwapiPerson>();
        string? pageUrl = firstPageUrl;

        while (pageUrl is not null)
        {
            var page = await httpClient.GetFromJsonAsync<SwapiPage>(pageUrl, JsonOptions, cancellationToken) 
            ?? throw new JsonException("The API returned an empty response.");

            allPeople.AddRange(page.Results);
            pageUrl = page.Next;
        }

        return allPeople;
    }
}
