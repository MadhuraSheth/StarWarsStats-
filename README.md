# Star Wars Character Statistics

A .NET 8 console application that retrieves every character from SWAPI and calculates average height/weight and their 95th percentiles.

## Requirements
- .NET 8 SDK
- Internet access to `https://swapi.py4e.com`

## Run
From the project directory:

```bash
dotnet run
```

Or from the solution root:

```bash
dotnet run --project src/StarWarsStats.Console/StarWarsStats.Console.csproj
```

## Project structure

```text
StarWarsStats/
├── README.md
└── src/
    └── StarWarsStats.Console/
        ├── StarWarsStats.Console.csproj
        ├── Program.cs
        ├── Models/
        │   ├── SwapiPerson.cs
        │   └── SwapiPage.cs
        ├── Services/
        │   └── SwapiPeopleService.cs
        └── Statistics/
            ├── CharacterStatistics.cs
            └── CharacterStatisticsCalculator.cs
```

## Design overview
- **Program.cs**: composition root; creates dependencies, calls the service/calculator and prints output.
- **Models**: DTOs representing the API's JSON response.
- **SwapiPeopleService**: API/network responsibility; follows the `next` link until there are no more pages.
- **CharacterStatisticsCalculator**: parsing, filtering, average and percentile calculations. It can be tested independently of the API.

## Data handling
- Values like `unknown`, `none`, `n/a`, blank values and non-numeric strings are excluded.
- Thousands separators (for example `1,567`) and decimal values are accepted.
- Averages are rounded to two decimal places.
- Percentiles use the **linear interpolation** method: sort the values and calculate the position as `(n - 1) * p`. For the 95th percentile, `p = 0.95`.
- If there are no valid measurements for a statistic, it displays `N/A`.

## Interview talking points
1. Pagination is driven by the API's `next` URL, rather than assuming a fixed number of pages.
2. `HttpClient` is reused for all requests rather than created inside the paging loop.
3. `async`/`await` prevents blocking while waiting for network I/O.
4. DTOs keep API JSON concerns separate from calculation logic.
5. The calculator is independent of the API and is easy to unit test with sample data.
6. `decimal` is used for measurements and calculations to avoid unnecessary floating-point representation issues.
7. Invalid values are filtered out before statistics are calculated.

## Limitations / possible enhancements
- Add unit tests (for parsing, empty collections, averages, percentile edge cases, and pagination).
- Add retry/backoff for transient API failures.
- Add logging and configurable API URL / timeout.
- Add cancellation support from a console Ctrl+C handler.
