namespace Backend.Db.Projections;

public record class HotelWithPriceRange
{
    public required int Id { get; init; }
    
    public required string Name { get; init; }

    public string? ThumbnailUrl { get; init; }

    public string Location { get; init; } = null!;

    public decimal StarRating { get; init; }

    public decimal RoomsFromPrice { get; init; }

    public decimal RoomsToPrice { get; init; }
}
