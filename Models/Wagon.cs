using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json;
using System.Collections.Generic;

namespace TicketManagement.Models
{
    public class Wagon
    {
        public int Id { get; set; }
        public int? TrainId { get; set; }     // Null = unassigned wagon template
        public int Number { get; set; }       // Wagon number (1, 2, 3...)
        public string Name { get; set; } = string.Empty; // Descriptive name (e.g. "First Class A")
        public int GridColumns { get; set; }  // X - width
        public int GridRows { get; set; }     // Y - height
        public string SeatLayout { get; set; } = "[]"; // JSON SeatCell[][]: rows × columns
        
        // Inheritance
        public int? TemplateId { get; set; }
        public bool InheritFromTemplate { get; set; }

        [NotMapped]
        public int SeatCount
        {
            get
            {
                var grid = GetLayoutGrid();
                return grid.Sum(row => row.Count(cell => cell.Type == 1));
            }
        }

        // Navigation properties
        public Train? Train { get; set; }
        
        [ForeignKey("TemplateId")]
        public Wagon? Template { get; set; }
        public ICollection<Wagon> Clones { get; set; } = new List<Wagon>();

        public SeatCell[][] GetLayoutGrid()
        {
            try
            {
                return JsonSerializer.Deserialize<SeatCell[][]>(SeatLayout) ?? [];
            }
            catch
            {
                return [];
            }
        }

        public bool IsSeatAt(int row, int column)
        {
            var grid = GetLayoutGrid();
            if (row < 1 || row > GridRows || column < 1 || column > GridColumns)
                return false;
            return grid[row - 1][column - 1].Type == 1;
        }
    }
}