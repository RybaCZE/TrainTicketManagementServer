using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TicketManagement.Data;

namespace TicketManagement.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TripsController : ControllerBase
    {
        private readonly AppDbContext _context;

        public TripsController(AppDbContext context)
        {
            _context = context;
        }

        // GET: api/trips
        [HttpGet]
        public async Task<ActionResult> GetTrips(
            [FromQuery] int? originId = null,
            [FromQuery] int? destinationId = null,
            [FromQuery] DateTime? date = null)
        {
            var query = _context.Trips
                .Include(t => t.Train)
                    .ThenInclude(tr => tr.Wagons)
                .Include(t => t.Stops)
                    .ThenInclude(s => s.Station)
                .Include(t => t.Tickets)
                .Include(t => t.Reservations)
                .AsQueryable();

            if (date.HasValue)
            {
                // Ensure UTC range query
                var startOfDay = DateTime.SpecifyKind(date.Value.Date, DateTimeKind.Utc);
                var endOfDay = startOfDay.AddDays(1);
                query = query.Where(t => t.TripDate >= startOfDay && t.TripDate < endOfDay);
            }

            // Filter by existence of stops in DB query
            if (originId.HasValue)
                query = query.Where(t => t.Stops.Any(s => s.StationId == originId));

            if (destinationId.HasValue)
                query = query.Where(t => t.Stops.Any(s => s.StationId == destinationId));

            var trips = await query.ToListAsync();

            // Filter by order (Direction) in memory
            if (originId.HasValue && destinationId.HasValue)
            {
                trips = trips.Where(t =>
                {
                    var startStop = t.Stops.FirstOrDefault(s => s.StationId == originId);
                    var endStop = t.Stops.FirstOrDefault(s => s.StationId == destinationId);
                    return startStop != null && endStop != null && startStop.Order < endStop.Order;
                }).ToList();
            }

            var result = trips.Select(t => new
            {
                t.Id,
                t.TrainId,
                Train = new
                {
                    t.Train.TrainNumber,
                    t.Train.Name,
                    TotalSeats = t.Train.Wagons.Sum(w => w.SeatCount)
                },
                Origin = t.Stops.OrderBy(s => s.Order).FirstOrDefault()?.Station.Name,
                Destination = t.Stops.OrderByDescending(s => s.Order).FirstOrDefault()?.Station.Name,
                t.TripDate,
                // Departure from the SEARCHED origin (if any), otherwise trip start
                DepartureTime = originId.HasValue 
                    ? t.Stops.FirstOrDefault(s => s.StationId == originId)?.DepartureTime 
                    : t.Stops.OrderBy(s => s.Order).FirstOrDefault()?.DepartureTime,
                
                // Arrival at the SEARCHED destination (if any), otherwise trip end
                ArrivalTime = destinationId.HasValue 
                    ? t.Stops.FirstOrDefault(s => s.StationId == destinationId)?.ArrivalTime 
                    : t.Stops.OrderByDescending(s => s.Order).FirstOrDefault()?.ArrivalTime,
                
                Stops = t.Stops.OrderBy(s => s.Order).Select(s => new
                {
                    StationName = s.Station.Name,
                    s.ArrivalTime,
                    s.DepartureTime,
                    s.Order
                }),
                Tickets = t.Tickets.Select(tk => new
                {
                    tk.Id,
                    tk.Name,
                    tk.Price
                }),
                AvailableSeats = t.Train.Wagons.Sum(w => w.SeatCount) - t.Reservations.Count(r => r.WagonNumber.HasValue && (r.IsPaid || r.ReservedAt > DateTime.UtcNow.AddMinutes(-15)))
            });

            return Ok(result);
        }

        // GET: api/trips/5
        [HttpGet("{id}")]
        public async Task<ActionResult> GetTrip(int id)
        {
            var trip = await _context.Trips
                .Include(t => t.Train)
                    .ThenInclude(tr => tr.Wagons)
                .Include(t => t.Stops)
                    .ThenInclude(s => s.Station)
                .Include(t => t.Tickets)
                .Include(t => t.Reservations)
                .FirstOrDefaultAsync(t => t.Id == id);

            if (trip == null)
                return NotFound();

            var orderedStops = trip.Stops.OrderBy(s => s.Order).ToList();

            return Ok(new
            {
                trip.Id,
                Train = new
                {
                    trip.Train.TrainNumber,
                    trip.Train.Name,
                    Wagons = trip.Train.Wagons.Select(w => new
                    {
                        w.Id,
                        w.Number,
                        w.Name,
                        w.GridColumns,
                        w.GridRows,
                        TotalSeats = w.SeatCount,
                        ReservedSeats = trip.Reservations.Count(r => r.WagonNumber == w.Number && (r.IsPaid || r.ReservedAt > DateTime.UtcNow.AddMinutes(-15))),
                        SeatLayout = w.GetLayoutGrid()
                    })
                },
                Origin = orderedStops.FirstOrDefault()?.Station.Name,
                Destination = orderedStops.LastOrDefault()?.Station.Name,
                trip.TripDate,
                DepartureTime = orderedStops.FirstOrDefault()?.DepartureTime,
                ArrivalTime = orderedStops.LastOrDefault()?.ArrivalTime,
                Stops = orderedStops.Select(s => new
                {
                    StationName = s.Station.Name,
                    s.ArrivalTime,
                    s.DepartureTime,
                    s.Order
                }),
                Tickets = trip.Tickets,
                TotalReservations = trip.Reservations.Count
            });
        }

        // GET: api/trips/5/seats - Get seat map for wagon selection
        [HttpGet("{id}/seats")]
        public async Task<ActionResult> GetAvailableSeats(int id)
        {
            var trip = await _context.Trips
                .Include(t => t.Train)
                    .ThenInclude(tr => tr.Wagons)
                .Include(t => t.Reservations)
                .FirstOrDefaultAsync(t => t.Id == id);

            if (trip == null)
                return NotFound();

            var seatMap = trip.Train.Wagons.Select(w =>
            {
                var layout = w.GetLayoutGrid();
                return new
                {
                    WagonId = w.Id,
                    WagonNumber = w.Number,
                    WagonName = w.Name,
                    w.GridColumns,
                    w.GridRows,
                    TotalSeats = w.SeatCount,
                    Grid = Enumerable.Range(0, layout.Length).Select(r => new
                    {
                        Row = r + 1,
                        Cells = Enumerable.Range(0, r < layout.Length ? layout[r].Length : 0).Select(c =>
                        {
                            var cell = layout[r][c];
                            var isSeat = cell.Type == 1;
                            return new
                            {
                                Column = c + 1,
                                IsSeat = isSeat,
                                Rotation = cell.Rotation,
                                IsReserved = isSeat && trip.Reservations.Any(
                                    res => res.WagonNumber == w.Number 
                                        && res.SeatRow == r + 1 
                                        && res.SeatColumn == c + 1
                                        && (res.IsPaid || res.ReservedAt > DateTime.UtcNow.AddMinutes(-15)))
                            };
                        })
                    })
                };
            });

            return Ok(seatMap);
        }
    }
}