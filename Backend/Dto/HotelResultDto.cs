using Backend.Db.Models;

namespace Backend.Dto;

public record class HotelResultDto
{
    public required int Id { get; init; }
    
    public required string Name { get; init; }

    public string? ThumbnailUrl { get; init; }

    public string Location { get; init; } = null!;

    public decimal StarRating { get; init;}
}

public record class HotelResultDiscountDto : HotelResultDto
{
    public decimal OriginalPrice { get; init; }

    public decimal DiscountedPrice { get; init; }
}

public record class HotelResultPriceRangeDto : HotelResultDto
{
    public decimal RoomsFromPrice { get; init; }

    public decimal RoomsToPrice { get; init; }
}

public record class HotelDetailsDto : HotelResultDto
{
    public double Latitude { get; init; }
    public double Longitude { get; init; }
    public List<RoomResponseDto> Rooms { get; init; } = null!;
}

public record class RoomResponseDto
{
    public string Name { get; init; } = null!;
    public string Description { get; init; } = null!;
    public decimal Price { get; init; }
    public int CapacityAdults { get; init; }
    public int CapacityChildren { get; init; }
    public int StockQuantity { get; init; }
    public decimal DiscountPercentage { get; init; }
    public decimal DiscountedPrice { get; init; }
    public List<string> ImageUrls { get; init; } = null!;
}