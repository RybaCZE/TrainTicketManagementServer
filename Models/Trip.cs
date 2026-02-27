namespace TicketManagement.Models
{
    public class Trip
    {
        public int Id { get; set; }
        public int TrainId { get; set; }
        public DateTime TripDate { get; set; }

        // Recurrence
        public RecurrenceType RecurrenceType { get; set; } = RecurrenceType.None;
        public int? RecurrenceIntervalDays { get; set; }   // For EveryXDays (e.g. 7 = weekly)
        public string? RecurrenceDays { get; set; }         // For DaysOfWeek (e.g. "Monday,Wednesday,Friday")
        public DateTime? RecurrenceEndDate { get; set; }    // When to stop generating
        public int? ParentTripId { get; set; }              // Links generated instances to the template
        public int? RouteTemplateId { get; set; }             // Which template was used to create this trip

        // Navigation properties
        public Train Train { get; set; } = null!;
        public Trip? ParentTrip { get; set; }
        public ICollection<Trip> ChildTrips { get; set; } = new List<Trip>();
        public ICollection<Stop> Stops { get; set; } = new List<Stop>(); // First stop (Order 0) is origin, last stop is destination
        public ICollection<Ticket> Tickets { get; set; } = new List<Ticket>(); // Ticket types for this trip
        public ICollection<Reservation> Reservations { get; set; } = new List<Reservation>();
    }
}