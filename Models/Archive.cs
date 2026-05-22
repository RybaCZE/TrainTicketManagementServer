namespace TicketManagement.Models
{
    public class ArchivedTrip
    {
        public int Id { get; set; }
        public int OriginalId { get; set; }
        public int TrainId { get; set; }
        public DateTime TripDate { get; set; }
        public DateTime ArchivedAt { get; set; }
        public ICollection<ArchivedStop> Stops { get; set; } = new List<ArchivedStop>();
        public ICollection<ArchivedTicket> Tickets { get; set; } = new List<ArchivedTicket>();
        public ICollection<ArchivedReservation> Reservations { get; set; } = new List<ArchivedReservation>();
    }

    public class ArchivedStop
    {
        public int Id { get; set; }
        public int ArchivedTripId { get; set; }
        public int StationId { get; set; }
        public DateTime ArrivalTime { get; set; }
        public DateTime DepartureTime { get; set; }
        public int Order { get; set; }
        public ArchivedTrip ArchivedTrip { get; set; } = null!;
    }

    public class ArchivedTicket
    {
        public int Id { get; set; }
        public int ArchivedTripId { get; set; }
        public string? Name { get; set; }
        public decimal Price { get; set; }
        public ArchivedTrip ArchivedTrip { get; set; } = null!;
    }

    public class ArchivedReservation
    {
        public int Id { get; set; }
        public int OriginalId { get; set; }
        public int ArchivedTripId { get; set; }
        public string? PassengerName { get; set; }
        public string? PassengerEmail { get; set; }
        public string? PassengerPhone { get; set; }
        public decimal Price { get; set; }
        public string? ReservationCode { get; set; }
        public bool IsPaid { get; set; }
        public int? WagonNumber { get; set; }
        public int? SeatRow { get; set; }
        public int? SeatColumn { get; set; }
        public DateTime ReservedAt { get; set; }
        public ArchivedTrip ArchivedTrip { get; set; } = null!;
    }
}
