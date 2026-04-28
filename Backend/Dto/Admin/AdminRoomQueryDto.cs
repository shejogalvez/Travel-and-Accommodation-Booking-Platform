namespace Backend.Dto.Admin;

public class AdminRoomQueryDto
{
    public int? HotelId { get; set; }
    public int? CapacityAdults { get; set; }
    public int? CapacityChildren { get; set; }
    public decimal? PriceFrom { get; set; }
    public decimal? PriceTo { get; set; }
    public decimal? DiscountPercentage { get; set; }
    public int LastId { get; set; } = 0;
    public int PageSize { get; set; } = 10;
}