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
    public virtual DbSet<CartItem> CartItems { get; set; }
    public virtual DbSet<ShoppingCart> ShoppingCarts { get; set; }
    public TravelAndBookingDbContext(DbContextOptions<TravelAndBookingDbContext> options)
        : base(options)
    {
    }

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);
        builder.Entity<User>(entity =>
        {
            entity.HasKey(user => user.Id);
            entity.HasIndex(nameof(User.Username)).IsUnique();
            entity.HasIndex(nameof(User.Email)).IsUnique();
        });
        builder.Entity<Hotel>(entity => { 
            entity.HasKey(hotel => hotel.Id);
            entity.Property(hotel => hotel.StarRating).HasPrecision(9, 7);
        });
        builder.Entity<City>(entity => {
            entity.HasKey(city => city.Id);
        });
        builder.Entity<Room>(entity => {
            entity.HasKey(room => room.Id);
            entity.Property(room => room.DiscountedPrice)
                .HasComputedColumnSql("[Price] * (1 - [DiscountPercentage])", stored: false)
                .HasPrecision(9, 2);
            entity.Property(room => room.Price)
                .HasPrecision(9, 2);
            entity.Property(room => room.DiscountPercentage)
                .HasPrecision(5, 4);
        });
        builder.Entity<Booking>(entity => {
            entity.HasKey(booking => booking.Id);
            entity.Property(b => b.TotalPrice).HasPrecision(19, 2);
        });
        builder.Entity<BookingItem>(entity => {
            entity.HasKey(bookingitem => bookingitem.Id);
            entity.Property(b => b.PricePerNight).HasPrecision(9, 2);
        });
        builder.Entity<Review>(entity => {
            entity.HasKey(review => review.Id);
        });
        builder.Entity<Amenity>(entity => {
            entity.HasKey(amenity => amenity.Id);
        });

        builder.Entity<ShoppingCart>(entity => {
            entity.HasKey(cart => cart.Id);
        });
        builder.Entity<CartItem>(entity => {
            entity.HasKey(ci => ci.Id);
            entity.HasOne(ci => ci.Room)
                .WithMany().HasForeignKey(ci => ci.RoomId);
            entity.Property(ci => ci.UnitPrice)
                .HasPrecision(9, 2);
            entity.Property(ci => ci.Discount)
                .HasPrecision(9, 2);
        });
    }
}
