namespace TicketManagement.Models
{
    public class RouteTemplateStop
    {
        public int Id { get; set; }
        public int RouteTemplateId { get; set; }
        public int StationId { get; set; }
        public int ArrivalOffsetMinutes { get; set; }   // Minutes after departure
        public int DepartureOffsetMinutes { get; set; }  // Minutes after departure
        public int Order { get; set; }

        // Navigation properties
        public RouteTemplate RouteTemplate { get; set; } = null!;
        public Station Station { get; set; } = null!;
    }
}
