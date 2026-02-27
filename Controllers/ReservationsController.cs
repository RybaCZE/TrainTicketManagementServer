using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TicketManagement.Data;
using TicketManagement.Models;

namespace TicketManagement.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ReservationsController : ControllerBase
    {
        private readonly AppDbContext _context;

        public ReservationsController(AppDbContext context)
        {
            _context = context;
        }

        // POST: api/reservations - Create reservation
        [HttpPost]
        [AllowAnonymous]
        public async Task<ActionResult<Reservation>> CreateReservation(CreateReservationDto dto)
        {
            var trip = await _context.Trips
                .Include(t => t.Train)
                    .ThenInclude(tr => tr.Wagons)
                .FirstOrDefaultAsync(t => t.Id == dto.TripId);

            if (trip == null)
                return NotFound("Trip not found");

            // If seat assignment requested, check availability
            if (dto.WagonNumber.HasValue && dto.SeatRow.HasValue && dto.SeatColumn.HasValue)
            {
                var wagon = trip.Train.Wagons.FirstOrDefault(w => w.Number == dto.WagonNumber);
                if (wagon == null)
                    return BadRequest("Wagon not found");

                if (!wagon.IsSeatAt(dto.SeatRow.Value, dto.SeatColumn.Value))
                    return BadRequest($"Position (row {dto.SeatRow}, column {dto.SeatColumn}) is not a valid seat.");

                // Check if seat already reserved
                var seatTaken = await _context.Reservations
                    .AnyAsync(r => r.TripId == dto.TripId
                                && r.WagonNumber == dto.WagonNumber
                                && r.SeatRow == dto.SeatRow
                                && r.SeatColumn == dto.SeatColumn
                                && (r.IsPaid || r.ReservedAt > DateTime.UtcNow.AddMinutes(-15)));

                if (seatTaken)
                    return BadRequest("Seat already reserved");
            }

            var reservation = new Reservation
            {
                TripId = dto.TripId,
                PassengerName = dto.PassengerName,
                PassengerEmail = dto.PassengerEmail,
                PassengerPhone = dto.PassengerPhone,
                Price = dto.Price,
                ReservationCode = GenerateReservationCode(),
                ReservedAt = DateTime.UtcNow,
                IsPaid = dto.IsPaid,
                WagonNumber = dto.WagonNumber,
                SeatRow = dto.SeatRow,
                SeatColumn = dto.SeatColumn
            };

            _context.Reservations.Add(reservation);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetReservation), new { id = reservation.Id }, reservation);
        }

        // GET: api/reservations/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Reservation>> GetReservation(int id)
        {
            var reservation = await _context.Reservations
                .Include(r => r.Trip)
                    .ThenInclude(t => t.Train)
                .Include(r => r.Trip.Stops)
                .FirstOrDefaultAsync(r => r.Id == id);

            if (reservation == null)
                return NotFound();

            return Ok(reservation);
        }

        // POST: api/reservations/batch
        [HttpPost("batch")]
        [AllowAnonymous]
        public async Task<ActionResult> CreateBatch(CreateReservationBatchDto dto)
        {
            if (dto.Items.Count == 0)
                return BadRequest("No items in reservation.");

            var trip = await _context.Trips
                .Include(t => t.Train)
                    .ThenInclude(tr => tr.Wagons)
                .Include(t => t.Tickets)
                .FirstOrDefaultAsync(t => t.Id == dto.TripId);

            if (trip == null)
                return NotFound("Trip not found");

            // Validate all seats first (Atomic check)
            var existingReservations = await _context.Reservations
                .Where(r => r.TripId == dto.TripId)
                .ToListAsync();

            foreach (var item in dto.Items)
            {
                if (item.WagonNumber.HasValue)
                {
                    var wagon = trip.Train.Wagons.FirstOrDefault(w => w.Number == item.WagonNumber);
                    if (wagon == null)
                        return BadRequest($"Wagon {item.WagonNumber} not found");

                    if (!wagon.IsSeatAt(item.SeatRow ?? 0, item.SeatColumn ?? 0))
                        return BadRequest($"Invalid seat position: Wagon {item.WagonNumber}, Row {item.SeatRow}, Col {item.SeatColumn}");

                    var isTaken = existingReservations.Any(r => 
                        r.WagonNumber == item.WagonNumber && 
                        r.SeatRow == item.SeatRow && 
                        r.SeatColumn == item.SeatColumn &&
                        (r.IsPaid || r.ReservedAt > DateTime.UtcNow.AddMinutes(-15))); // Ignore expired unpaid reservations
                    
                    if (isTaken)
                        return BadRequest($"Seat in Wagon {item.WagonNumber}, Row {item.SeatRow}, Col {item.SeatColumn} is already reserved.");
                }
            }

            var reservationCode = GenerateReservationCode();
            var reservations = new List<Reservation>();

            foreach (var item in dto.Items)
            {
                var ticket = trip.Tickets.FirstOrDefault(t => t.Id == item.TicketId);
                if (ticket == null)
                    return BadRequest($"Ticket type {item.TicketId} not found.");

                var res = new Reservation
                {
                    TripId = dto.TripId,
                    PassengerName = dto.MainPassengerName, // Using main contact for all for now, or could extend DTO
                    PassengerEmail = dto.MainPassengerEmail,
                    PassengerPhone = dto.MainPassengerPhone,
                    Price = ticket.Price,
                    TicketName = ticket.Name,
                    ReservationCode = reservationCode,
                    ReservedAt = DateTime.UtcNow,
                    IsPaid = false,
                    WagonNumber = item.WagonNumber,
                    SeatRow = item.SeatRow,
                    SeatColumn = item.SeatColumn
                };
                reservations.Add(res);
                _context.Reservations.Add(res);
            }

            await _context.SaveChangesAsync();

            return Ok(new { ReservationCode = reservationCode, Count = reservations.Count });
        }

        // GET: api/reservations/code/ABC123
        [HttpGet("code/{code}")]
        [AllowAnonymous]
        public async Task<ActionResult> GetReservationByCode(string code)
        {
            var reservations = await _context.Reservations
                .Include(r => r.Trip)
                    .ThenInclude(t => t.Train)
                .Include(r => r.Trip.Stops)
                    .ThenInclude(s => s.Station)
                .Where(r => r.ReservationCode == code)
                .ToListAsync();

            if (reservations.Count == 0)
                return NotFound();

            var first = reservations.First();
            var orderedStops = first.Trip.Stops.OrderBy(s => s.Order).ToList();

            return Ok(new
            {
                // Common info from first record
                ReservationCode = first.ReservationCode,
                PassengerName = first.PassengerName,
                PassengerEmail = first.PassengerEmail,
                PassengerPhone = first.PassengerPhone,
                ReservedAt = first.ReservedAt,
                IsPaid = first.IsPaid,
                TotalPrice = reservations.Sum(r => r.Price),
                
                Trip = new
                {
                    Origin = orderedStops.FirstOrDefault()?.Station.Name,
                    Destination = orderedStops.LastOrDefault()?.Station.Name,
                    first.Trip.TripDate,
                    DepartureTime = orderedStops.FirstOrDefault()?.DepartureTime,
                    ArrivalTime = orderedStops.LastOrDefault()?.ArrivalTime,
                    Train = first.Trip.Train.Name,
                    Stops = orderedStops.Select(s => new
                    {
                        StationName = s.Station.Name,
                        s.ArrivalTime,
                        s.DepartureTime,
                        s.Order
                    })
                },
                
                // List of items
                Items = reservations.Select(r => new
                {
                    r.Id,
                    r.Price,
                    r.TicketName,
                    r.WagonNumber,
                    r.SeatRow,
                    r.SeatColumn
                })
            });
        }

        // GET: api/reservations/trip/5
        [HttpGet("trip/{tripId}")]
        [Authorize(Roles = "Admin,Conductor,Cashier")]
        public async Task<ActionResult> GetTripReservations(int tripId)
        {
            var reservations = await _context.Reservations
                .Where(r => r.TripId == tripId)
                .OrderBy(r => r.WagonNumber)
                .ThenBy(r => r.SeatRow)
                .ThenBy(r => r.SeatColumn)
                .Select(r => new
                {
                    r.Id,
                    r.ReservationCode,
                    r.PassengerName,
                    r.Price,
                    r.IsPaid,
                    r.WagonNumber,
                    r.SeatRow,
                    r.SeatColumn
                })
                .ToListAsync();

            return Ok(reservations);
        }

        // DELETE: api/reservations/5
        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> CancelReservation(int id)
        {
            var reservation = await _context.Reservations.FindAsync(id);
            if (reservation == null)
                return NotFound();

            _context.Reservations.Remove(reservation);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        // POST: api/reservations/ABC123/pay
        [HttpPost("{code}/pay")]
        [AllowAnonymous]
        public async Task<ActionResult> PayReservation(string code)
        {
            var reservations = await _context.Reservations
                .Where(r => r.ReservationCode == code)
                .ToListAsync();

            if (reservations.Count == 0)
                return NotFound("Reservation not found.");

            if (reservations.All(r => r.IsPaid))
                return BadRequest("Reservation is already paid.");

            foreach (var res in reservations)
            {
                res.IsPaid = true;
            }

            await _context.SaveChangesAsync();

            return Ok(new { message = "Payment successful.", code });
        }

        private string GenerateReservationCode()
        {
            return Guid.NewGuid().ToString("N").Substring(0, 8).ToUpper();
        }
    }

    public class CreateReservationDto
    {
        public int TripId { get; set; }
        public string PassengerName { get; set; } = string.Empty;
        public string PassengerEmail { get; set; } = string.Empty;
        public string? PassengerPhone { get; set; }
        public decimal Price { get; set; }
        public bool IsPaid { get; set; }
        public int? WagonNumber { get; set; }  // Optional
        public int? SeatRow { get; set; }      // Optional - row in the 2D grid
        public int? SeatColumn { get; set; }   // Optional - column in the 2D grid
    }

    public class CreateReservationBatchDto
    {
        public int TripId { get; set; }
        public string MainPassengerName { get; set; } = string.Empty;
        public string MainPassengerEmail { get; set; } = string.Empty;
        public string? MainPassengerPhone { get; set; }
        public List<ReservationItemDto> Items { get; set; } = new();
    }

    public class ReservationItemDto
    {
        public int TicketId { get; set; }
        public int? WagonNumber { get; set; }
        public int? SeatRow { get; set; }
        public int? SeatColumn { get; set; }
    }
}