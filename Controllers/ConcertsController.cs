using ArsMagnaOrgani.Data;
using ArsMagnaOrgani.Models;
using Microsoft.AspNetCore.Mvc;

namespace ArsMagnaOrgani.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ConcertsController : ControllerBase
{
    private readonly FestivalData _data;

    public ConcertsController(FestivalData data)
    {
        _data = data;
    }

    [HttpGet]
    public ActionResult<IEnumerable<Concert>> GetAll()
    {
        return _data.Concerts.OrderBy(c => c.StartsAt).ToList();
    }

    [HttpGet("{id:int}/upcoming")]
    public ActionResult<bool> IsUpcoming(int id)
    {
        var concert = _data.Concerts.FirstOrDefault(c => c.Id == id);
        return concert is null ? NotFound() : concert.IsUpcoming;
    }

    [HttpGet("date/{date:datetime}")]
    public ActionResult<IEnumerable<Concert>> GetByDate(DateTime date)
    {
        var from = date.Date;
        var to = from.AddDays(1);

        return _data.Concerts
            .Where(c => c.StartsAt >= from && c.StartsAt < to)
            .OrderBy(c => c.StartsAt)
            .ToList();
    }

    [HttpGet("{id:int}")]
    public ActionResult<Concert> GetById(int id)
    {
        var concert = _data.Concerts.FirstOrDefault(c => c.Id == id);
        return concert is null ? NotFound() : concert;
    }
}
