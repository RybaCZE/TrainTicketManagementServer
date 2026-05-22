using Microsoft.EntityFrameworkCore;
using TicketManagement.Data;
using TicketManagement.Models;

namespace TicketManagement.Services
{
    public class TripArchiveService : BackgroundService
    {
        private readonly IServiceScopeFactory _scopeFactory;

        public TripArchiveService(IServiceScopeFactory scopeFactory)
        {
            _scopeFactory = scopeFactory;
        }

        protected override async Task ExecuteAsync(CancellationToken ct)
        {
            while (!ct.IsCancellationRequested)
            {
                await ArchiveOldTrips();
                //await Task.Delay(TimeSpan.FromHours(24), ct);
                await Task.Delay(TimeSpan.FromSeconds(10), ct);
            }
        }

        private async Task ArchiveOldTrips()
        {
            using var scope = _scopeFactory.CreateScope();
            var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();

            var cutoff = DateTime.UtcNow.AddDays(-1);

            var oldTrips = await db.Trips
                .Include(t => t.Stops)
                .Include(t => t.Tickets)
                .Include(t => t.Reservations)
                .Where(t => t.TripDate < cutoff && t.ParentTripId == null)
                .ToListAsync();

            if (!oldTrips.Any()) return;

            foreach (var trip in oldTrips)
            {
                var archived = new ArchivedTrip
                {
                    OriginalId = trip.Id,
                    TrainId = trip.TrainId,
                    TripDate = trip.TripDate,
                    ArchivedAt = DateTime.UtcNow,
                    Stops = trip.Stops.Select(s => new ArchivedStop
                    {
                        StationId = s.StationId,
                        ArrivalTime = s.ArrivalTime,
                        DepartureTime = s.DepartureTime,
                        Order = s.Order
                    }).ToList(),
                    Tickets = trip.Tickets.Select(t => new ArchivedTicket
                    {
                        Name = t.Name,
                        Price = t.Price
                    }).ToList(),
                    Reservations = trip.Reservations.Select(r => new ArchivedReservation
                    {
                        OriginalId = r.Id,
                        PassengerName = r.PassengerName,
                        PassengerEmail = r.PassengerEmail,
                        PassengerPhone = r.PassengerPhone,
                        Price = r.Price,
                        ReservationCode = r.ReservationCode,
                        IsPaid = r.IsPaid,
                        WagonNumber = r.WagonNumber,
                        SeatRow = r.SeatRow,
                        SeatColumn = r.SeatColumn,
                        ReservedAt = r.ReservedAt
                    }).ToList()
                };

                await db.ArchivedTrips.AddAsync(archived);
                db.Trips.Remove(trip); // cascades to stops, tickets, reservations
            }

            await db.SaveChangesAsync();
        }

    }
}
