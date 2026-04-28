using Backend.Db;
using Backend.Db.Models;
using Backend.Db.Repository;
using Backend.Db.Utils;
using Backend.Dto;

namespace Backend.ECommerce;

public interface IBookingService
{
    Task<Result<Booking>> CreateBooking(ShoppingCart cart);
}

public class BookingService(IUnitOfWork unitOfWork) : IBookingService
{
    public async Task<Result<Booking>> CreateBooking(ShoppingCart cart)
    {
        var bookingRepository = unitOfWork.Repository<Booking>();
        var roomRepository = unitOfWork.Repository<Room>();
        var bookingItems = cart.CartItems.Select(ci => new BookingItem
        {
            RoomId = ci.RoomId,
            PricePerNight = ci.UnitPrice - ci.Discount
        }).ToArray();
        var booking = new Booking
        {
            UserId = cart.UserId,
            CheckIn = cart.CheckInDate,
            CheckOut = cart.CheckOutDate,
            TotalPrice = bookingItems.Sum(bi => bi.PricePerNight),
            ConfirmationNumber = Guid.NewGuid().ToString(),
            BookingItems = bookingItems,
        };

        var notFoundRoomIds = new List<int>();
        foreach (var bi in bookingItems)
        {
            if ((await roomRepository.GetByIdAsync(bi.RoomId)) is null)
            {
                notFoundRoomIds.Add(bi.RoomId);
            }
        }
        if (notFoundRoomIds.Count > 0)
        {
            return Error.NotFound($"Rooms with id's: [{string.Join(", ", notFoundRoomIds)}] were not found");
        }

        await unitOfWork.BeginTransaction(System.Data.IsolationLevel.RepeatableRead);
        foreach (var bi in bookingItems)
        {
            var bookedRoom = await roomRepository.FirstOrDefaultAsync(
                r => r.Id == bi.RoomId
                && r.BookingItems.All(
                    bi => bi.Booking.CheckOut < cart.CheckInDate
                    || bi.Booking.CheckIn > cart.CheckOutDate
                )
            );
            if (bookedRoom is null)
            {
                await unitOfWork.RollbackTransaction();
                return Error.Conflict("This room is already booked in the selected time period");
            }
        }
        await bookingRepository.AddAsync(booking);

        var saveResult = await unitOfWork.CommitTransaction();

        return saveResult
            .ToResult(booking);
    }
}