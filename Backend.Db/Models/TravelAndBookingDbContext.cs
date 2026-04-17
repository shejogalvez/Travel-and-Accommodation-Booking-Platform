using Microsoft.EntityFrameworkCore;

namespace Backend.Db.Models;

public class TravelAndBookingDbContext : DbContext
{
    public virtual DbSet<User> Users { get; set; }
    public virtual DbSet<Hotel> Hotels { get; set; }
    public virtual DbSet<City> Cities { get; set; }
    public virtual DbSet<Room> Rooms { get; set; }
    public virtual DbSet<Booking> Bookings { get; set; }
    public virtual DbSet<BookingItem> BookingItems { get; set; }
    public virtual DbSet<Review> Reviews { get; set; }
    public virtual DbSet<Amenity> Amenities { get; set; }
    public TravelAndBookingDbContext(DbContextOptions<TravelAndBookingDbContext> options)
        : base(options)
    {
    }

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);
        builder.Entity<User>()
            .HasKey(user => user.Id);
        builder.Entity<User>()
            .HasIndex(nameof(User.Username)).IsUnique();
        builder.Entity<User>()
            .HasIndex(nameof(User.Email)).IsUnique();
        builder.Entity<Hotel>()
            .HasKey(hotel => hotel.Id);
        builder.Entity<City>()
            .HasKey(city => city.Id);
        builder.Entity<Room>()
            .HasKey(room => room.Id);
        builder.Entity<Room>()
            .Property(room => room.DiscountedPrice)
            .HasComputedColumnSql("[Price] * (1 - [DiscountPercentage])", stored: false);
        builder.Entity<Booking>()
            .HasKey(booking => booking.Id);
        builder.Entity<BookingItem>()
            .HasKey(bookingItem => bookingItem.Id);
        builder.Entity<Review>()
            .HasKey(review => review.Id);
        builder.Entity<Amenity>()
            .HasKey(amenity => amenity.Id);
    }
}
