using ArsMagnaOrgani.Models;
using System.Text.Json;

namespace ArsMagnaOrgani.Data;

public sealed class FestivalData
{
    public FestivalData(IReadOnlyList<FestivalCity> cities, IReadOnlyList<Concert> concerts)
    {
        Cities = cities;
        Concerts = concerts;
    }

    public IReadOnlyList<FestivalCity> Cities { get; }

    public IReadOnlyList<Concert> Concerts { get; }

    public static FestivalData Load(string filePath)
    {
        return JsonSerializer.Deserialize<FestivalData>(File.ReadAllText(filePath))
            ?? throw new InvalidOperationException($"Unable to load festival data from '{filePath}'.");
    }
}
