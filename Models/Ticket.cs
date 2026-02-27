namespace TicketManagement.Models
{
    public class Ticket
    {
        public int Id { get; set; }
        public int TripId { get; set; }
        public string Name { get; set; } = string.Empty; // e.g., "Adult", "Child", "Student"
        public decimal Price { get; set; }

        // Navigation property
        public Trip Trip { get; set; } = null!;
    }
}