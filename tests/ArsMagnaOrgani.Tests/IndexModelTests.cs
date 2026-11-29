using ArsMagnaOrgani.Data;
using ArsMagnaOrgani.Models;
using ArsMagnaOrgani.Pages;
using Xunit;

namespace ArsMagnaOrgani.Tests;

public class IndexModelTests
{
    private static readonly DateTime Day = new(2026, 6, 1);

    private static IndexModel CreateModel(string? lang, params Concert[] concerts) =>
        new(new FestivalData(
            new[] { new FestivalCity { Id = 1, City = "Ліда" } },
            concerts))
        {
            Lang = lang
        };

    [Fact]
    public void OnGet_DefaultsToBelarusian()
    {
        var model = CreateModel(null);

        model.OnGet();

        Assert.Equal("be", model.Language);
        Assert.Equal("Фестываль арганнай музыкі", model.T("tagline"));
    }

    [Fact]
    public void OnGet_UsesRequestedLanguage()
    {
        var model = CreateModel("en");

        model.OnGet();

        Assert.Equal("en", model.Language);
        Assert.Equal("Organ music festival", model.T("tagline"));
    }

    [Fact]
    public void OnGet_NormalizesUnsupportedLanguage()
    {
        var model = CreateModel("fr");

        model.OnGet();

        Assert.Equal("be", model.Language);
    }

    [Fact]
    public void OnGet_SortsConcertsByStartsAt()
    {
        var model = CreateModel(
            null,
            new Concert { Id = 2, StartsAt = Day.AddHours(2) },
            new Concert { Id = 1, StartsAt = Day });

        model.OnGet();

        Assert.Equal(new[] { 1, 2 }, model.Concerts.Select(c => c.Id));
    }

    [Fact]
    public void OnGet_ExposesCities()
    {
        var model = CreateModel(null);

        model.OnGet();

        var city = Assert.Single(model.Cities);
        Assert.Equal("Ліда", city.City);
    }

    [Fact]
    public void T_WhenKeyIsMissing_ReturnsKey()
    {
        var model = CreateModel(null);

        model.OnGet();

        Assert.Equal("missing", model.T("missing"));
    }
}
