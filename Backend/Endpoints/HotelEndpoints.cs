using Backend.Db.Models;
using Backend.Db.Repository;
using Backend.Dto;
using Backend.Utils;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;

namespace Backend.Endpoints;

[Route("api/hotel")]
[Authorize]
public class HotelEndpoints(HotelRepository repository) : ControllerBase
{
    
    [HttpGet]
    [Route("trending")]
    public async Task<Ok<IEnumerable<HotelResultDto>>> TrendingHotels()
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

    [HttpGet]
    [Route("recent/{userId}")]
    public async Task<Ok<IEnumerable<HotelResultPriceRangeDto>>> RecentlyVisitedHotels(
        [FromServices] IRandomGenerator random,
        int userId)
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

    [HttpGet]
    [Route("/featured")]
    public async Task<Ok<IEnumerable<HotelResultDiscountDto>>> FeaturedHotels(
        [FromServices] IRandomGenerator random)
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

    [HttpGet]
    [Route("")]
    public async Task<Ok<IEnumerable<HotelResultDto>>> SearchHotels(
        [FromQuery] HotelSearchRequest request)
    {
        var checkInDate = request.CheckInDate ?? DateTime.UtcNow;
        var checkOutDate = request.CheckOutDate ?? DateTime.UtcNow.AddDays(1);
        var amenities = request.Amenities ?? [];
        // Super query with extra sprinkles
        var dbResult = await repository.GetPaginatedAsync(
            count: request.Count,
            lastId: request.LastHotelId,
            // Simple match on the name or city
            x => (x.City.Name.Contains(request.SearchInput) 
                || x.Name.Contains(request.SearchInput))
            // Check that hotels has at least {rooms} rooms that satsify that...
            && request.Rooms <= x.Rooms.Count(r => 
                // There are no bookings between the input date range
                r.BookingItems.All(
                    bi => bi.Booking.CheckOut < checkInDate
                    || bi.Booking.CheckIn > checkOutDate
                )
                // room has capacity solicited 
                && r.CapacityAdults >= request.Adults
                && r.CapacityChildren >= request.Children
                // room price is between range
                && r.DiscountedPrice >= request.PriceFrom
                && r.DiscountedPrice <= request.PriceTo
            )
            // Check that hotel has all amenities
            && amenities.All(amenityName => x.Amenities.Select(a => a.Name).Contains(amenityName))
            
            , includeProperties: nameof(City)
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

    
    [HttpGet]
    [Route("{hotelId:int}")]
    public async Task<Results<Ok<Hotel>, NotFound<ErrorDetail>>> GetHotelDetails(
        int hotelId,
        [FromQuery] bool includeAmenities = false,
        [FromQuery] bool includeImages = false,
        [FromQuery] bool includeReviews = false)
    {
        var result = await repository.GetByIdAsync(hotelId, includeAmenities, includeImages, includeReviews);
        if (result is null)
        {
            return TypedResults.NotFound(new ErrorDetail("Hotel not found"));
        }
        return TypedResults.Ok(result);
    }
}