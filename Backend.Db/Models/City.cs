namespace Backend.Db.Models;

public class City : BaseEntity
{
    public string Name { get; set; } = null!;
    public string Country { get; set; } = null!;
    public string PostOffice { get; set; } = null!;

    public ICollection<Hotel> Hotels { get; set; } = null!;
}