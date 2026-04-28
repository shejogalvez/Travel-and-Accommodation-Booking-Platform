namespace Backend.Dto.Admin;

public class AdminHotelQueryDto
{
    public string? Name { get; set; }
    public int? CityId { get; set; }
    public int? StarRating { get; set; }
    public string? ThumbnailImage { get; set; }
    public string? Description { get; set; }
    public string? Owner { get; set; }
    public int LastId { get; set; } = 0;
    public int PageSize { get; set; } = 10;
}