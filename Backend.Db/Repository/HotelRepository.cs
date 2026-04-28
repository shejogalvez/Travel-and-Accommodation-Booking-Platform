using System.Diagnostics;
using Backend.Db.Models;
using Backend.Db.Projections;
using Backend.Db.Utils.Extensions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Backend.Db.Repository;

public class HotelRepository(
    TravelAndBookingDbContext context)
    : Repository<Hotel>(context)
{
    public async Task<List<HotelWithDiscountedRoom>> GetHotelsWithDiscountedRoomsAsync(int maxCount = int.MaxValue)
    {
        var hotelsWithDiscounts = _context.Hotels
            .Include(hotel => hotel.City)
            .Where(hotel => hotel.Rooms.Any(
                room => room.DiscountPercentage > 0
            ))
            .Select(hotel => new HotelWithDiscountedRoom() {
                Hotel = hotel,
                DiscountedRoom = hotel.Rooms.OrderByDescending(room => room.DiscountPercentage).First(),
            })
            .OrderByDescending(hdr => hdr.DiscountedRoom.DiscountPercentage)
            .Take(maxCount)
            .ToListAsync();
        return await hotelsWithDiscounts;
    }

    public async Task<List<HotelWithPriceRange>> GetLastVisitedHotelsByUserAsync(int userId, int maxCount = int.MaxValue)
    {
        var hotelsVisitedByUser = await _context.Bookings.Where(x => x.UserId == userId)
            .OrderByDescending(x => x.CheckIn)
            .SelectMany(x => x.BookingItems)
            .Select(x => x.Room.Hotel).Distinct()
            .Select(hotel => new HotelWithPriceRange()
            {
                Id = hotel.Id,
                Name = hotel.Name,
                ThumbnailUrl = hotel.ThumbnailImage,
                Location = hotel.City.Name,
                RoomsFromPrice = hotel.Rooms.Min(r => r.DiscountedPrice),
                RoomsToPrice = hotel.Rooms.Max(r => r.DiscountedPrice),
                StarRating = hotel.StarRating,
            })
            .Take(maxCount)
            .ToListAsync();

        return hotelsVisitedByUser;
    }

    public async Task<List<Hotel>> GetMostVisitedHotelsAsync(int maxCount = int.MaxValue)
    {
        var hotelsVisitedByUser = _context.Hotels
            .Include(x => x.City)
            .Where(x => x.Rooms.Any(r => r.BookingItems.Count != 0))
            .OrderBy(x => x.Rooms.Sum(r => r.BookingItems.Count))
            .Take(maxCount)
            .ToListAsync();

        return await hotelsVisitedByUser;
    }

    public async Task<Hotel?> GetByIdAsync(
        int Id,
        bool includeRooms = false,
        bool includeAmenities = false,
        bool includeImages = false,
        bool includeReviews = false)
    {
        return await _context.Hotels
            .Where(x => x.Id == Id)
            .IncludeIf(x => x.Rooms, includeRooms)
            .IncludeIf(x => x.Images, includeImages)
            .IncludeIf(x => x.Amenities, includeAmenities)
            .IncludeIf(x => x.Reviews, includeReviews)
            .AsSplitQuery()
            .FirstOrDefaultAsync();
    }

    public async Task<List<Room>> GetHotelRooms(int Id)
    {
        return await _context.Rooms.Where(r => r.HotelId == Id).Include(r => r.Images).ToListAsync();
    }
}