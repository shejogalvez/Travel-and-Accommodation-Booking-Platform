using Backend.Db.Models;
using Backend.Db.Repository;
using Backend.Dto;
using Backend.Utils;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;

namespace Backend.Endpoints;
public static class HotelEndpoints
{
    public static RouteGroupBuilder MapHotelEndpoints(this RouteGroupBuilder group)
    {
        group.MapGet("/", SearchHotels);
        group.MapGet("/featured", FeaturedHotels);
        group.MapGet("/recent/{userId}", RecentlyVisitedHotels);
        group.MapGet("/trending", TrendingHotels);
        group.MapGet("/{hotelId}", GetHotelDetails);

        return group;
    }

    public static async Task<Ok<IEnumerable<HotelResultDto>>> TrendingHotels([FromServices] HotelRepository repository)
    {
        var dbResult = await repository.GetMostVisitedHotelsAsync(maxCount: 5);
        var result = dbResult.Select(hotel => new HotelResultDto()
        {
            Id = hotel.Id,
            Name = hotel.Name,
            ThumbnailUrl = hotel.ThumbnailImage,
            Location = hotel.City.Name,
            StarRating = hotel.StarRating,
        });
        return TypedResults.Ok(result);
    }

    public static async Task<Ok<IEnumerable<HotelResultPriceRangeDto>>> RecentlyVisitedHotels([FromServices] HotelRepository repository, [FromServices] RandomGenerator random, int userId)
    {
        var dbResult = await repository.GetLastVisitedHotelsByUserAsync(userId, maxCount: random.NextInt(minValue: 3, maxValue: 5));
        var result = dbResult.Select(hotel => new HotelResultPriceRangeDto()
        {
            Id = hotel.Id,
            Name = hotel.Name,
            ThumbnailUrl = hotel.ThumbnailImage,
            Location = hotel.City.Name,
            RoomsFromPrice = hotel.Rooms.Min(r => r.DiscountedPrice),
            RoomsToPrice = hotel.Rooms.Max(r => r.DiscountedPrice),
            StarRating = hotel.StarRating,
        });
        return TypedResults.Ok(result);
    }

    public static async Task<Ok<IEnumerable<HotelResultDiscountDto>>> FeaturedHotels([FromServices] HotelRepository repository, [FromServices] RandomGenerator random)
    {
        var dbResult = await repository.GetHotelsWithDiscountedRoomsAsync(maxCount: random.NextInt(minValue: 3, maxValue: 5));
        var result = dbResult.Select(x => new HotelResultDiscountDto()
        {
            Id = x.Hotel.Id,
            Name = x.Hotel.Name,
            ThumbnailUrl = x.Hotel.ThumbnailImage,
            Location = x.Hotel.City.Name,
            OriginalPrice = x.DiscountedRoom.Price,
            DiscountedPrice = x.DiscountedRoom.DiscountedPrice,
            StarRating = x.Hotel.StarRating,
        });
        return TypedResults.Ok(result);
    }

    public static async Task<Ok<IEnumerable<HotelResultDto>>> SearchHotels(
        [FromServices] HotelRepository repository,
        [FromQuery] string searchInput = "",
        [FromQuery] DateTime? checkInDate = null,
        [FromQuery] DateTime? checkOutDate = null,
        [FromQuery] int adults = 2,
        [FromQuery] int children = 0,
        [FromQuery] int rooms = 1,
        [FromQuery] decimal priceFrom = 0,
        [FromQuery] decimal priceTo = decimal.MaxValue,
        [FromQuery] string[]? amenities = null,
        [FromQuery] int count = 10,
        [FromQuery] int lastHotelId = 0)
    {
        checkInDate ??= DateTime.UtcNow;
        checkOutDate ??= DateTime.UtcNow.AddDays(1);
        amenities ??= [];
        // Super query with extra sprinkles
        var dbResult = await repository.GetFilteredPaginatedAsync(
            count: count,
            lastId: lastHotelId,
            // Simple match on the name
            x => x.City.Name.Contains(searchInput) 
                || x.Name.Contains(searchInput),
            // Check that hotels has {rooms} rooms that satsify that...
            x => rooms <= x.Rooms.Count(r => 
                // There are no bookings between the input date range
                r.BookingItems.All(
                    bi => bi.Booking.CheckOut < checkInDate
                    || bi.Booking.CheckIn > checkOutDate
                )
                // each room has capacity solicited 
                && r.CapacityAdults >= adults
                && r.CapacityChildren >= children
                // each room price is between range
                && r.DiscountedPrice >= priceFrom
                && r.DiscountedPrice <= priceTo
            ),
            // Check that hotel has all amenities
            hotel => amenities.All(amenityName => hotel.Amenities.Select(a => a.Name).Contains(amenityName))
        );
        var result = dbResult.Select(hotel => new HotelResultDto()
        {
            Id = hotel.Id,
            Name = hotel.Name,
            ThumbnailUrl = hotel.ThumbnailImage,
            Location = hotel.City.Name,
            StarRating = hotel.StarRating,
        });
        return TypedResults.Ok(result);
    }

    
    private static async Task<Results<Ok<Hotel>, NotFound>> GetHotelDetails([FromServices] HotelRepository repository, int hotelId)
    {
        var result = await repository.GetByIdAsync(hotelId, includeRooms: true, includeAmenities: true, includeReviews: true);
        if (result is null)
        {
            return TypedResults.NotFound();
        }
        return TypedResults.Ok(result);
    }
}