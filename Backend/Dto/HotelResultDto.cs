namespace Backend.Dto;

public class HotelResultDto
{
    public required int Id { get; set; }
    
    public required string Name { get; set; }

    public string? ThumbnailUrl { get; set; }

    public string Location { get; set; } = null!;

    public decimal StarRating { get; set;}
}

public class HotelResultDiscountDto : HotelResultDto
{
    public decimal OriginalPrice { get; set; }

    public decimal DiscountedPrice { get; set; }
}

public class HotelResultPriceRangeDto : HotelResultDto
{
    public decimal RoomsFromPrice { get; set; }

    public decimal RoomsToPrice { get; set; }
}