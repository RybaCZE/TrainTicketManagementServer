namespace TicketManagement.Models
{
    public class Station
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string? Location { get; set; } // Optional: City, address, etc.

        // Navigation property
        public ICollection<Stop> Stops { get; set; } = new List<Stop>();
    }
}