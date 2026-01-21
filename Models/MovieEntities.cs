using System.ComponentModel.DataAnnotations;

namespace Booking.Api.Models
{
    public class MovieShow
    {
        public int Id { get; set; }
        public int TotalSeats { get; set; }
    }

    public class Seat
    {
        public int Id { get; set; }
        public int ShowId { get; set; }
        public string SeatNumber { get; set; } = string.Empty;
    }

    public class SeatLock
    {
        [Key]
        public Guid LockId { get; set; }
        public int SeatId { get; set; }
        public int ShowId { get; set; }
        public DateTime LockedAt { get; set; }
        public DateTime ExpiresAt { get; set; }
        public string Status { get; set; } = "Held";
    }

    public class SeatBooking
    {
        [Key]
        public Guid BookingId { get; set; }
        public int SeatId { get; set; }
        public int ShowId { get; set; }
        public string Status { get; set; } = "Confirmed";
        public DateTime CreatedAt { get; set; }
    }
     public class HoldSeatsRequest
    {
        public List<int> SeatIds { get; set; } = new();
    }
    public class ConfirmBookingRequest
    {
        public Guid LockId { get; set; }
    }
}
