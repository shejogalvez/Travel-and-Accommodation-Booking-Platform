namespace Backend.Dto.Admin;

public class AdminCityQueryDto
{
    public string? Name { get; set; }
    public string? Country { get; set; }
    public string? PostOffice { get; set; }
    public int LastId { get; set; } = 0;
    public int PageSize { get; set; } = 10;
}