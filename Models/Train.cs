namespace TicketManagement.Models
{
    public class Train
    {
        public int Id { get; set; }
        public string TrainNumber { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;

        // Navigation properties
        public ICollection<Wagon> Wagons { get; set; } = new List<Wagon>();
        public ICollection<Trip> Trips { get; set; } = new List<Trip>();
    }
}