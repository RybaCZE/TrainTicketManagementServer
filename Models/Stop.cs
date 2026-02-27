namespace TicketManagement.Models
{
    public class Stop
    {
        public int Id { get; set; }
        public int TripId { get; set; }
        public int StationId { get; set; }
        public DateTime ArrivalTime { get; set; }
        public DateTime DepartureTime { get; set; }
        public int Order { get; set; } 

        // Navigation properties
        public Trip Trip { get; set; } = null!;
        public Station Station { get; set; } = null!;
    }
}