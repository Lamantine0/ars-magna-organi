using ArsMagnaOrgani.Data;
using ArsMagnaOrgani.Models;
using Microsoft.AspNetCore.Mvc;

namespace ArsMagnaOrgani.Controllers;

[ApiController]
[Route("api/[controller]")]
public class FestivalCitiesController : ControllerBase
{
    private readonly FestivalData _data;

    public FestivalCitiesController(FestivalData data)
    {
        _data = data;
    }

    [HttpGet]
    public ActionResult<IEnumerable<FestivalCity>> GetAll()
    {
        return _data.Cities.ToList();
    }

    [HttpGet("search")]
    public ActionResult<IEnumerable<FestivalCity>> Search([FromQuery] string city)
    {
        if (string.IsNullOrWhiteSpace(city))
        {
            return BadRequest("City parameter is required.");
        }

        return _data.Cities
            .Where(c => c.City.Contains(city, StringComparison.OrdinalIgnoreCase))
            .ToList();
    }
}
