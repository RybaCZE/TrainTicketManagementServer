namespace TicketManagement.Models
{
    public class RouteTemplate
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public int TrainId { get; set; }

        // Navigation properties
        public Train Train { get; set; } = null!;
        public ICollection<RouteTemplateStop> Stops { get; set; } = new List<RouteTemplateStop>();
        public ICollection<RouteTemplateTicket> Tickets { get; set; } = new List<RouteTemplateTicket>();
    }
}
