namespace Backend.Db.Models;

public class City : BaseEntity
{
    public required string Name { get; set; }
    public required string Country { get; set; }
    public string? PostOffice { get; set; }

    public ICollection<Hotel> Hotels { get; set; } = null!;
}