using ArsMagnaOrgani.Data;
using ArsMagnaOrgani.Models;
using Xunit;

namespace ArsMagnaOrgani.Tests;

public class FestivalDataTests
{
    [Fact]
    public void Load_DeserializesCitiesAndConcerts()
    {
        var path = Path.Combine(Path.GetTempPath(), $"festival-{Guid.NewGuid():N}.json");
        File.WriteAllText(path, """
        {
          "Cities": [{ "Id": 1, "City": "Ліда", "Description": "", "IsPast": false }],
          "Concerts": [{ "Id": 2, "StartsAt": "2026-05-30T15:30:00", "Title": "Открытие", "Performers": "Орган", "Program": "", "IsPast": false }]
        }
        """);

        try
        {
            var data = FestivalData.Load(path);

            var city = Assert.Single(data.Cities);
            Assert.Equal(1, city.Id);
            Assert.Equal("Ліда", city.City);

            var concert = Assert.Single(data.Concerts);
            Assert.Equal(2, concert.Id);
            Assert.Equal(new DateTime(2026, 5, 30, 15, 30, 0), concert.StartsAt);
            Assert.Equal("Открытие", concert.Title);
            Assert.Equal("Орган", concert.Performers);
        }
        finally
        {
            File.Delete(path);
        }
    }

    [Fact]
    public void Load_ReadsAllFestivalRecords()
    {
        var data = FestivalData.Load(FindSourceDataFile());

        Assert.Equal(9, data.Cities.Count);
        Assert.Equal(29, data.Concerts.Count);
    }

    private static string FindSourceDataFile()
    {
        for (var directory = new DirectoryInfo(AppContext.BaseDirectory); directory is not null; directory = directory.Parent)
        {
            var path = Path.Combine(directory.FullName, "Data", "festival.json");
            if (File.Exists(path))
            {
                return path;
            }
        }

        throw new FileNotFoundException("Data/festival.json was not found.");
    }
}
