namespace TicketManagement.Models
{
    public class Reservation
    {
        public int Id { get; set; }
        public int TripId { get; set; }

        // Passenger info
        public string PassengerName { get; set; } = string.Empty;
        public string PassengerEmail { get; set; } = string.Empty;
        public string? PassengerPhone { get; set; }

        // Booking info
        public decimal Price { get; set; }
        public string TicketName { get; set; } = string.Empty; // e.g. "Adult", "Child"
        public string ReservationCode { get; set; } = string.Empty;
        public DateTime ReservedAt { get; set; }
        public bool IsPaid { get; set; }

        // Seat assignment (optional - can be null if no seat assigned yet)
        public int? WagonNumber { get; set; }
        public int? SeatRow { get; set; }
        public int? SeatColumn { get; set; }

        // Navigation property
        public Trip Trip { get; set; } = null!;
    }
}