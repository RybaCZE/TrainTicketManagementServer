namespace TicketManagement.Models
{
    public class RouteTemplateTicket
    {
        public int Id { get; set; }
        public int RouteTemplateId { get; set; }
        public string Name { get; set; } = string.Empty;
        public decimal Price { get; set; }

        // Navigation property
        public RouteTemplate RouteTemplate { get; set; } = null!;
    }
}
