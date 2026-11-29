using System.Text.Json.Serialization;

namespace ArsMagnaOrgani.Models;

public class Concert
{
    public int Id { get; set; }

    public DateTime StartsAt { get; set; }

    public string Title { get; set; } = string.Empty;

    public string Performers { get; set; } = string.Empty;

    public string Program { get; set; } = string.Empty;

    public bool IsPast { get; set; }

    [JsonIgnore]
    public bool IsUpcoming => StartsAt >= DateTime.Now;
}
