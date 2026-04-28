namespace Backend.Dto.Admin;


public record AddCityDto
{    public required string Name { get; init; }
    public required string Country { get; init; }
    public required string PostOffice { get; init; }
}

public record AddHotelDto
{
    public required string Name { get; init; }
    public required int CityId { get; init; }
    public required string Owner { get; init; }
    public double Latitude { get; init; }
    public double Longitude { get; init; }
}

public record AddRoomDto
{
    public required int HotelId { get; init; }
    public required string Number { get; init; }
    public string? Description { get; init; }
    public required int Adults { get; init; }
    public required int Children { get; init; }
    public int Price { get; init; }
    public decimal DiscountPercentage { get; init; }
}

public record UpdateCityDto : AddCityDto { public required int CityId; }
public record UpdateHotelDto : AddHotelDto { public required int HotelId; }
public record UpdateRoomDto : AddRoomDto { public required int RoomId; }