namespace Backend.Db.Models;

public class Hotel : BaseEntity
{
    public required string Name { get; set; }

    public City City { get; set; } = null!;

    public decimal StarRating { get; set; }

    public string? Description { get; set; }

    public double Latitude { get; set; }

    public double Longitude { get; set; }

    public ICollection<Room> Rooms { get; set; } = null!;

    public ICollection<Review> Reviews { get; set; } = null!;

    public ICollection<Amenity> Amenities { get; set; } = null!;

    public ICollection<Image<Hotel>> Images { get; set; } = null!;

    public string? ThumbnailImage { get; set; }
}