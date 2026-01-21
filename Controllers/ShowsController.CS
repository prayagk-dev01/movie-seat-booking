using Booking.Api.Data;
using Booking.Api.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;


namespace Booking.Api.Controllers
{
    [ApiController]
    [Route("api/shows")]
    public class ShowsController : ControllerBase
    {
        private readonly AppDbContext _context;

        public ShowsController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet("{showId}/seats/summary")]
        public async Task<IActionResult> GetSeatSummary(int showId)
        {
            var totalSeats = await _context.Seats
                .CountAsync(s => s.ShowId == showId);

            var bookedSeats = await _context.Bookings
                .CountAsync(b =>
                    b.ShowId == showId &&
                    b.Status == "Confirmed");

            var heldSeats = await _context.SeatLocks
                .CountAsync(l =>
                    l.ShowId == showId &&
                    l.Status == "Held" &&
                    l.ExpiresAt > DateTime.UtcNow);

            var availableSeats = totalSeats - bookedSeats - heldSeats;

            return Ok(new
            {
                Total = totalSeats,
                Available = availableSeats,
                Held = heldSeats,
                Booked = bookedSeats
            });
        }
        [HttpPost("{showId}/seats/hold")]
        public async Task<IActionResult> HoldSeats(int showId, HoldSeatsRequest request)
        {
            if (request.SeatIds == null || request.SeatIds.Count == 0)
                return BadRequest("No seats selected");

            using var transaction = await _context.Database.BeginTransactionAsync();

            try
            {
                foreach (var seatId in request.SeatIds)
                {
                    var isBooked = await _context.Bookings
                        .AnyAsync(b => b.SeatId == seatId && b.Status == "Confirmed");

                    if (isBooked)
                        return Conflict($"Seat {seatId} is already booked");

                    var activeLock = await _context.SeatLocks
                        .FirstOrDefaultAsync(l =>
                            l.SeatId == seatId &&
                            l.Status == "Held" &&
                            l.ExpiresAt > DateTime.UtcNow);

                    if (activeLock != null)
                        return Conflict($"Seat {seatId} is already held");
                }

                // 3. Lock seats
                var lockId = Guid.NewGuid();
                var now = DateTime.UtcNow;

                foreach (var seatId in request.SeatIds)
                {
                    _context.SeatLocks.Add(new SeatLock
                    {
                        LockId = lockId,
                        SeatId = seatId,
                        ShowId = showId,
                        LockedAt = now,
                        ExpiresAt = now.AddMinutes(5),
                        Status = "Held"
                    });
                }

                await _context.SaveChangesAsync();
                await transaction.CommitAsync();

                return Ok(new
                {
                    LockId = lockId,
                    ExpiresAt = now.AddMinutes(5)
                });
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        }


        [HttpPost("seats/confirm")]
        public async Task<IActionResult> ConfirmBooking(ConfirmBookingRequest request)
        {
            using var transaction = await _context.Database.BeginTransactionAsync();

            var locks = await _context.SeatLocks
                .Where(l => l.LockId == request.LockId && l.Status == "Held" && l.ExpiresAt > DateTime.UtcNow)
                .ToListAsync();

            if (!locks.Any())
                return BadRequest("Lock expired or invalid");

            var bookingId = Guid.NewGuid();

            foreach (var seatLock in locks)
            {
                _context.Bookings.Add(new SeatBooking
                {
                    BookingId = bookingId,
                    SeatId = seatLock.SeatId,
                    ShowId = seatLock.ShowId,
                    CreatedAt = DateTime.UtcNow,
                    Status = "Confirmed"
                });

                seatLock.Status = "Completed";
            }

            await _context.SaveChangesAsync();
            await transaction.CommitAsync();

            return Ok(new
            {
                BookingId = bookingId,
                SeatsBooked = locks.Count
            });
        }

    }

}
