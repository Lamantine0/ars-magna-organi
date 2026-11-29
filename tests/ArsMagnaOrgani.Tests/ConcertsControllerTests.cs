using ArsMagnaOrgani.Controllers;
using ArsMagnaOrgani.Data;
using ArsMagnaOrgani.Models;
using Microsoft.AspNetCore.Mvc;
using Xunit;

namespace ArsMagnaOrgani.Tests;

public class ConcertsControllerTests
{
    private static readonly DateTime Day = new(2026, 6, 1);

    private static ConcertsController CreateController(params Concert[] concerts) =>
        new(new FestivalData(Array.Empty<FestivalCity>(), concerts));

    [Fact]
    public void GetAll_ReturnsConcertsOrderedByStartsAt()
    {
        var controller = CreateController(
            new Concert { Id = 2, StartsAt = Day.AddHours(2) },
            new Concert { Id = 1, StartsAt = Day });

        var result = controller.GetAll();

        var concerts = Assert.IsAssignableFrom<IEnumerable<Concert>>(result.Value);
        Assert.Equal(new[] { 1, 2 }, concerts.Select(c => c.Id));
    }

    [Fact]
    public void GetByDate_ReturnsOnlyConcertsForThatDate()
    {
        var controller = CreateController(
            new Concert { Id = 1, StartsAt = Day },
            new Concert { Id = 2, StartsAt = Day.AddDays(1) },
            new Concert { Id = 3, StartsAt = Day.AddHours(3) });

        var result = controller.GetByDate(Day);

        var concerts = Assert.IsAssignableFrom<IEnumerable<Concert>>(result.Value);
        Assert.Equal(new[] { 1, 3 }, concerts.Select(c => c.Id));
    }

    [Fact]
    public void GetById_WhenFound_ReturnsConcert()
    {
        var controller = CreateController(new Concert { Id = 7, StartsAt = Day });

        var result = controller.GetById(7);

        Assert.Equal(7, Assert.IsType<Concert>(result.Value).Id);
    }

    [Fact]
    public void GetById_WhenMissing_ReturnsNotFound()
    {
        var result = CreateController().GetById(99);

        Assert.IsType<NotFoundResult>(result.Result);
    }

    [Fact]
    public void IsUpcoming_WhenConcertIsFuture_ReturnsTrue()
    {
        var controller = CreateController(new Concert { Id = 1, StartsAt = DateTime.Now.AddDays(1) });

        var result = controller.IsUpcoming(1);

        Assert.True(result.Value);
    }

    [Fact]
    public void IsUpcoming_WhenConcertIsPast_ReturnsFalse()
    {
        var controller = CreateController(new Concert { Id = 1, StartsAt = DateTime.Now.AddDays(-1) });

        var result = controller.IsUpcoming(1);

        Assert.False(result.Value);
    }

    [Fact]
    public void IsUpcoming_WhenMissing_ReturnsNotFound()
    {
        var result = CreateController().IsUpcoming(99);

        Assert.IsType<NotFoundResult>(result.Result);
    }
}
