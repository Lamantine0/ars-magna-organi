namespace ArsMagnaOrgani.Models;

public class FestivalCity
{
    public int Id { get; set; }

    public string City { get; set; } = string.Empty;

    public string Description { get; set; } = string.Empty;

    public bool IsPast { get; set; }
}
