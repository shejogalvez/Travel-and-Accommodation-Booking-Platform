using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Backend.Dto;

public record class HotelSearchRequest
{
    public string SearchInput { get; set; } = "";
    public DateTime? CheckInDate { get; set; } = null;
    public DateTime? CheckOutDate { get; set; } = null;
    public int Adults { get; set; } = 2;
    public int Children { get; set; } = 0;
    public int Rooms { get; set; } = 1;
    public decimal PriceFrom { get; set; } = 0;
    public decimal PriceTo { get; set; } = decimal.MaxValue;
    public string[]? Amenities { get; set; } = null;
    public int Count { get; set; } = 10;
    public int LastHotelId { get; set; } = 0;
}
