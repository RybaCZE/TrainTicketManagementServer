namespace TicketManagement.Models
{
    public class Seat
    {
        public int Id { get; set; }
        public int WagonId { get; set; }
        public string SeatNumber { get; set; } = string.Empty; // "1A", "2B", etc.
        public bool IsWindowSeat { get; set; }
        public bool IsReserved { get; set; }

        // Navigation properties
        public Wagon Wagon { get; set; } = null!;
        public Reservation? Reservation { get; set; }
    }
}
