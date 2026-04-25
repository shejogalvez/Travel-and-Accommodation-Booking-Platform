namespace Backend.Db.Models;

public class Hotel : BaseEntity
{
    public required string Name { get; set; }

    public int CityId { get; set; }
    
    public City City { get; set; } = null!;

    // Onwer was made a string to not overcomplicate my life
    public string? Owner { get; set; }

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