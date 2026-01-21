using Booking.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace Booking.Api.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options) { }

        public DbSet<MovieShow> MovieShows => Set<MovieShow>();
        public DbSet<Seat> Seats => Set<Seat>();
        public DbSet<SeatLock> SeatLocks => Set<SeatLock>();
        public DbSet<SeatBooking> Bookings => Set<SeatBooking>();
    }   
}
