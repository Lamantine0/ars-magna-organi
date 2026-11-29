using ArsMagnaOrgani.Controllers;
using ArsMagnaOrgani.Data;
using ArsMagnaOrgani.Models;
using Microsoft.AspNetCore.Mvc;
using Xunit;

namespace ArsMagnaOrgani.Tests;

public class FestivalCitiesControllerTests
{
    private static FestivalCitiesController CreateController(params FestivalCity[] cities) =>
        new(new FestivalData(cities, Array.Empty<Concert>()));

    [Fact]
    public void GetAll_ReturnsAllCities()
    {
        var controller = CreateController(
            new FestivalCity { Id = 1, City = "Ліда" },
            new FestivalCity { Id = 2, City = "Пінск" });

        var result = controller.GetAll();

        var cities = Assert.IsAssignableFrom<IEnumerable<FestivalCity>>(result.Value);
        Assert.Equal(new[] { "Ліда", "Пінск" }, cities.Select(c => c.City));
    }

    [Fact]
    public void Search_IsCaseInsensitive()
    {
        var controller = CreateController(
            new FestivalCity { Id = 1, City = "Ліда" },
            new FestivalCity { Id = 2, City = "Мінск" });

        var result = controller.Search("ліда");

        var cities = Assert.IsAssignableFrom<IEnumerable<FestivalCity>>(result.Value);
        var city = Assert.Single(cities);
        Assert.Equal("Ліда", city.City);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void Search_WhenCityIsBlank_ReturnsBadRequest(string city)
    {
        var result = CreateController().Search(city);

        Assert.IsType<BadRequestObjectResult>(result.Result);
    }
}
