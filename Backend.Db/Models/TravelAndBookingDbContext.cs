using Microsoft.EntityFrameworkCore;

namespace Backend.Db.Models;

public class TravelAndBookingDbContext : DbContext
{
    public virtual DbSet<User> Users { get; set; }
    public TravelAndBookingDbContext(DbContextOptions<TravelAndBookingDbContext> options)
        : base(options)
    {
    }

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);
        builder.Entity<User>()
            .HasKey(user => user.UserId);
        builder.Entity<User>()
            .HasIndex(nameof(User.Username), nameof(User.Email))
            .IsUnique();
    }
}
