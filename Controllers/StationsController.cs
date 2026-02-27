using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TicketManagement.Data;

namespace TicketManagement.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class StationsController : ControllerBase
    {
        private readonly AppDbContext _context;

        public StationsController(AppDbContext context)
        {
            _context = context;
        }

        // GET: api/stations
        [HttpGet]
        public async Task<ActionResult> GetStations()
        {
            var stations = await _context.Stations
                .OrderBy(s => s.Name)
                .Select(s => new { s.Id, s.Name, s.Location })
                .ToListAsync();
            return Ok(stations);
        }
    }
}
