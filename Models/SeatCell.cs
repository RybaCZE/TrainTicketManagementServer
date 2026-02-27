namespace TicketManagement.Models
{
    public class SeatCell
    {
        public int Type { get; set; }     // 0 = empty, 1 = seat
        public int Rotation { get; set; } // 0, 90, 180, 270 degrees
    }
}
