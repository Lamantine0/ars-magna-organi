using ArsMagnaOrgani.Models;
using System.Text.Json;
using Xunit;

namespace ArsMagnaOrgani.Tests;

public class ConcertTests
{
    [Fact]
    public void IsUpcoming_WhenStartsInFuture_ReturnsTrue()
    {
        var concert = new Concert { StartsAt = DateTime.Now.AddDays(1) };

        Assert.True(concert.IsUpcoming);
    }

    [Fact]
    public void IsUpcoming_WhenStartedInPast_ReturnsFalse()
    {
        var concert = new Concert { StartsAt = DateTime.Now.AddDays(-1) };

        Assert.False(concert.IsUpcoming);
    }

    [Fact]
    public void IsUpcoming_IsNotSerialized()
    {
        var json = JsonSerializer.Serialize(new Concert { StartsAt = DateTime.Now });

        Assert.DoesNotContain("isUpcoming", json);
    }
}
