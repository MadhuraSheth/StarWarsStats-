namespace StarWarsStats.ConsoleApp.Models;

public sealed class SwapiPage
{
    public List<SwapiPerson> Results { get; init; } = [];
    public string? Next { get; init; }
}
