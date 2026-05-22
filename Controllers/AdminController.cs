using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.Security.Claims;
using System.Text.Json;
using TicketManagement.Data;
using TicketManagement.Models;

namespace TicketManagement.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize(Roles = "Admin")] // Only admins can access
    public class AdminController : ControllerBase
    {
        private readonly AppDbContext _context;

        public AdminController(AppDbContext context)
        {
            _context = context;
        }

        // GET: api/admin/users
        [HttpGet("users")]
        public async Task<ActionResult> GetUsers()
        {
            var users = await _context.Users
                .Select(u => new
                {
                    u.Id,
                    u.Username,
                    u.Role
                })
                .ToListAsync();

            return Ok(users);
        }

        // GET: api/admin/users/5
        [HttpGet("users/{id}")]
        public async Task<ActionResult> GetUser(int id)
        {
            var user = await _context.Users
                .Where(u => u.Id == id)
                .Select(u => new
                {
                    u.Id,
                    u.Username,
                    u.Role
                })
                .FirstOrDefaultAsync();

            if (user == null)
            {
                return NotFound($"User with ID {id} not found.");
            }

            return Ok(user);
        }

        // POST: api/admin/users
        [HttpPost("users")]
        public async Task<ActionResult> CreateUser(CreateUserDto dto)
        {
            if (await _context.Users.AnyAsync(u => u.Username == dto.Username))
            {
                return BadRequest("Username already exists.");
            }

            var user = new User
            {
                Username = dto.Username,
                PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.Password),
                Role = dto.Role
            };

            _context.Users.Add(user);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetUser), new { id = user.Id }, new
            {
                user.Id,
                user.Username,
                user.Role
            });
        }

        // PUT: api/admin/users/5
        [HttpPut("users/{id}")]
        public async Task<ActionResult> UpdateUser(int id, UpdateUserDto dto)
        {
            var user = await _context.Users.FindAsync(id);

            if (user == null)
            {
                return NotFound($"User with ID {id} not found.");
            }

            if (!string.IsNullOrEmpty(dto.Username) && dto.Username != user.Username)
            {
                if (await _context.Users.AnyAsync(u => u.Username == dto.Username && u.Id != id))
                {
                    return BadRequest("Username already exists.");
                }
                user.Username = dto.Username;
            }

            if (!string.IsNullOrEmpty(dto.Password))
            {
                user.PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.Password);
            }

            if (!string.IsNullOrEmpty(dto.Role))
            {
                user.Role = dto.Role;
            }

            await _context.SaveChangesAsync();

            return Ok(new
            {
                user.Id,
                user.Username,
                user.Role,
                message = "User updated successfully."
            });
        }

        // PATCH: api/admin/users/5/role
        [HttpPatch("users/{id}/role")]
        public async Task<ActionResult> ChangeUserRole(int id, ChangeRoleDto dto)
        {
            var user = await _context.Users.FindAsync(id);

            if (user == null)
            {
                return NotFound($"User with ID {id} not found.");
            }

            user.Role = dto.Role;
            await _context.SaveChangesAsync();

            return Ok(new
            {
                user.Id,
                user.Username,
                user.Role,
                message = $"User role changed to {dto.Role} successfully."
            });
        }

        // DELETE: api/admin/users/5
        [HttpDelete("users/{id}")]
        public async Task<ActionResult> DeleteUser(int id)
        {
            var currentUserId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            if (id == currentUserId)
            {
                return BadRequest("Cannot delete your own account.");
            }

            var user = await _context.Users.FindAsync(id);

            if (user == null)
            {
                return NotFound($"User with ID {id} not found.");
            }

            _context.Users.Remove(user);
            await _context.SaveChangesAsync();

            return Ok(new { message = $"User '{user.Username}' deleted successfully." });
        }

        // POST: api/admin/wagons
        [HttpPost("wagons")]
        public async Task<ActionResult> CreateWagon(CreateWagonDto dto)
        {
            var validationError = ValidateWagonLayout(dto.GridColumns, dto.GridRows, dto.SeatLayout);
            if (validationError != null)
                return BadRequest(validationError);

            var wagon = new Wagon
            {
                Number = dto.Number,
                Name = dto.Name,
                GridColumns = dto.GridColumns,
                GridRows = dto.GridRows,
                SeatLayout = JsonSerializer.Serialize(dto.SeatLayout)
            };

            _context.Wagons.Add(wagon);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetWagon), new { id = wagon.Id }, new
            {
                wagon.Id,
                wagon.Number,
                wagon.Name,
                wagon.GridColumns,
                wagon.GridRows,
                wagon.SeatCount,
                SeatLayout = dto.SeatLayout
            });
        }

        // PUT: api/admin/wagons/5 - Edit wagon layout (the "editor")
        [HttpPut("wagons/{id}")]
        public async Task<ActionResult> UpdateWagon(int id, CreateWagonDto dto)
        {
            var wagon = await _context.Wagons.FindAsync(id);

            if (wagon == null)
                return NotFound($"Wagon with ID {id} not found.");

            // 1. If updating a CLONE (has TrainId)
            if (wagon.TrainId.HasValue)
            {
                if (dto.InheritFromTemplate.HasValue)
                {
                    wagon.InheritFromTemplate = dto.InheritFromTemplate.Value;
                }

                if (wagon.InheritFromTemplate)
                {
                    // If inheritance is ON, reset layout to template
                    if (wagon.TemplateId.HasValue)
                    {
                        var template = await _context.Wagons.FindAsync(wagon.TemplateId.Value);
                        if (template != null)
                        {
                            wagon.Name = template.Name; // Optional: inherit name too? Let's say yes for consistency
                            wagon.GridColumns = template.GridColumns;
                            wagon.GridRows = template.GridRows;
                            wagon.SeatLayout = template.SeatLayout;

                            // Skip validation of DTO layout since we are using the template's
                        }
                    }
                }
                else
                {
                    // Custom update (Inheritance OFF)
                    var validationError = ValidateWagonLayout(dto.GridColumns, dto.GridRows, dto.SeatLayout);
                    if (validationError != null)
                        return BadRequest(validationError);

                    // Check active reservations
                    var tripIds = await _context.Trips
                        .Where(t => t.TrainId == wagon.TrainId)
                        .Select(t => t.Id)
                        .ToListAsync();

                    var seatReservations = await _context.Reservations
                        .Where(r => tripIds.Contains(r.TripId)
                                 && r.WagonNumber == wagon.Number
                                 && r.SeatRow.HasValue && r.SeatColumn.HasValue)
                        .Select(r => new { r.TripId, r.ReservationCode, r.SeatRow, r.SeatColumn })
                        .ToListAsync();

                    foreach (var res in seatReservations)
                    {
                        var row = res.SeatRow!.Value;
                        var col = res.SeatColumn!.Value;

                        if (row > dto.GridRows || col > dto.GridColumns
                            || dto.SeatLayout[row - 1][col - 1].Type != 1)
                        {
                            return BadRequest($"Cannot remove seat at row {row}, column {col} — it has an active reservation (trip {res.TripId}, code {res.ReservationCode}).");
                        }
                    }

                    wagon.Number = dto.Number;
                    wagon.Name = dto.Name;
                    wagon.GridColumns = dto.GridColumns;
                    wagon.GridRows = dto.GridRows;
                    wagon.SeatLayout = JsonSerializer.Serialize(dto.SeatLayout);
                }
            }
            // 2. If updating a TEMPLATE (no TrainId)
            else
            {
                var validationError = ValidateWagonLayout(dto.GridColumns, dto.GridRows, dto.SeatLayout);
                if (validationError != null)
                    return BadRequest(validationError);

                wagon.Name = dto.Name;
                wagon.GridColumns = dto.GridColumns;
                wagon.GridRows = dto.GridRows;
                wagon.SeatLayout = JsonSerializer.Serialize(dto.SeatLayout);

                // Propagate changes to inheriting clones
                var inheritingClones = await _context.Wagons
                    .Where(w => w.TemplateId == id && w.InheritFromTemplate == true)
                    .ToListAsync();

                foreach (var clone in inheritingClones)
                {
                    clone.Name = dto.Name;
                    clone.GridColumns = dto.GridColumns;
                    clone.GridRows = dto.GridRows;
                    clone.SeatLayout = wagon.SeatLayout;
                }
            }

            await _context.SaveChangesAsync();

            return Ok(new
            {
                wagon.Id,
                wagon.Number,
                wagon.Name,
                wagon.TrainId,
                wagon.GridColumns,
                wagon.GridRows,
                wagon.SeatCount,
                SeatLayout = wagon.GetLayoutGrid(),
                wagon.InheritFromTemplate,
                message = "Wagon updated successfully."
            });
        }

        // GET: api/admin/wagons
        [HttpGet("wagons")]
        public async Task<ActionResult> GetWagons([FromQuery] bool? unassigned = null, [FromQuery] int? trainId = null)
        {
            var query = _context.Wagons.AsQueryable();

            if (unassigned == true)
                query = query.Where(w => w.TrainId == null);

            if (trainId.HasValue)
                query = query.Where(w => w.TrainId == trainId.Value);

            var wagons = await query.ToListAsync();

            return Ok(wagons.Select(w => new
            {
                w.Id,
                w.Number,
                w.Name,
                w.TrainId,
                w.GridColumns,
                w.GridRows,
                w.SeatCount,
                SeatLayout = w.GetLayoutGrid()
            }));
        }

        // GET: api/admin/wagons/5
        [HttpGet("wagons/{id}")]
        public async Task<ActionResult> GetWagon(int id)
        {
            var wagon = await _context.Wagons.FindAsync(id);

            if (wagon == null)
                return NotFound($"Wagon with ID {id} not found.");

            return Ok(new
            {
                wagon.Id,
                wagon.Number,
                wagon.Name,
                wagon.TrainId,
                wagon.GridColumns,
                wagon.GridRows,
                wagon.SeatCount,
                SeatLayout = wagon.GetLayoutGrid()
            });
        }

        // DELETE: api/admin/wagons/5
        [HttpDelete("wagons/{id}")]
        public async Task<ActionResult> DeleteWagon(int id)
        {
            var wagon = await _context.Wagons.FindAsync(id);

            if (wagon == null)
                return NotFound($"Wagon with ID {id} not found.");

            if (wagon.TrainId.HasValue)
            {
                var hasReservations = await _context.Trips
                    .Where(t => t.TrainId == wagon.TrainId)
                    .SelectMany(t => t.Reservations)
                    .AnyAsync(r => r.WagonNumber == wagon.Number);

                if (hasReservations)
                    return BadRequest($"Cannot delete wagon '{wagon.Name}' — it has active reservations. Unassign or cancel reservations first.");
            }

            _context.Wagons.Remove(wagon);
            await _context.SaveChangesAsync();

            return Ok(new { message = $"Wagon '{wagon.Name}' deleted successfully." });
        }

        // POST: api/admin/trains
        [HttpPost("trains")]
        public async Task<ActionResult<Train>> CreateTrain(CreateTrainDto dto)
        {
            var train = new Train
            {
                TrainNumber = dto.TrainNumber,
                Name = dto.Name
            };

            _context.Trains.Add(train);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetTrains), new { id = train.Id }, new
            {
                train.Id,
                train.TrainNumber,
                train.Name
            });
        }

        // POST: api/admin/trains/{trainId}/wagons (Clone & Add)
        [HttpPost("trains/{trainId}/wagons")]
        public async Task<ActionResult> AddWagonsToTrain(int trainId, AddWagonClonesDto dto)
        {
            var train = await _context.Trains
                .Include(t => t.Wagons)
                .FirstOrDefaultAsync(t => t.Id == trainId);

            if (train == null)
                return NotFound($"Train with ID {trainId} not found.");

            // Determine the starting number for new wagons
            int nextNumber = train.Wagons.Any() ? train.Wagons.Max(w => w.Number) + 1 : 1;

            var newWagons = new List<Wagon>();

            foreach (var templateId in dto.WagonIds)
            {
                // Fetch the template (as no tracking, so we don't accidentally modify it)
                var template = await _context.Wagons
                    .AsNoTracking()
                    .FirstOrDefaultAsync(w => w.Id == templateId);

                if (template == null)
                    return BadRequest($"Wagon template with ID {templateId} not found.");

                // Create a clone
                var clone = new Wagon
                {
                    TrainId = trainId,
                    Number = nextNumber++,
                    Name = template.Name,
                    GridColumns = template.GridColumns,
                    GridRows = template.GridRows,
                    SeatLayout = template.SeatLayout,
                    TemplateId = template.Id,      // Link back to template
                    InheritFromTemplate = true     // Enable inheritance by default
                };

                _context.Wagons.Add(clone);
                newWagons.Add(clone);
            }

            await _context.SaveChangesAsync();

            return Ok(new
            {
                message = $"Added {newWagons.Count} wagon clones to train '{train.Name}'.",
                AddedWagons = newWagons.Select(w => new { w.Id, w.Number, w.Name })
            });
        }

        // DELETE: api/admin/trains/{trainId}/wagons/{wagonId}
        [HttpDelete("trains/{trainId}/wagons/{wagonId}")]
        public async Task<ActionResult> UnassignWagonFromTrain(int trainId, int wagonId)
        {
            var wagon = await _context.Wagons.FirstOrDefaultAsync(w => w.Id == wagonId && w.TrainId == trainId);

            if (wagon == null)
                return NotFound($"Wagon {wagonId} is not assigned to train {trainId}.");

            wagon.TrainId = null;
            await _context.SaveChangesAsync();

            return Ok(new { message = $"Wagon '{wagon.Name}' unassigned from train {trainId}." });
        }

        // GET: api/admin/trains
        [HttpGet("trains")]
        public async Task<ActionResult> GetTrains()
        {
            var trains = await _context.Trains
                .Include(t => t.Wagons)
                .ToListAsync();

            return Ok(trains);
        }

        // GET: api/admin/trains/5
        [HttpGet("trains/{id}")]
        public async Task<ActionResult> GetTrain(int id)
        {
            var train = await _context.Trains
                .Include(t => t.Wagons)
                .FirstOrDefaultAsync(t => t.Id == id);

            if (train == null)
                return NotFound($"Train with ID {id} not found.");

            return Ok(train);
        }

        // PUT: api/admin/trains/5
        [HttpPut("trains/{id}")]
        public async Task<ActionResult> UpdateTrain(int id, UpdateTrainDto dto)
        {
            var train = await _context.Trains.FindAsync(id);

            if (train == null)
                return NotFound($"Train with ID {id} not found.");

            if (!string.IsNullOrEmpty(dto.TrainNumber) && dto.TrainNumber != train.TrainNumber)
            {
                if (await _context.Trains.AnyAsync(t => t.TrainNumber == dto.TrainNumber && t.Id != id))
                    return BadRequest($"Train number '{dto.TrainNumber}' is already in use.");

                train.TrainNumber = dto.TrainNumber;
            }

            if (!string.IsNullOrEmpty(dto.Name))
            {
                train.Name = dto.Name;
            }

            await _context.SaveChangesAsync();

            return Ok(new
            {
                train.Id,
                train.TrainNumber,
                train.Name,
                message = "Train updated successfully."
            });
        }

        // DELETE: api/admin/trains/5
        [HttpDelete("trains/{id}")]
        public async Task<ActionResult> DeleteTrain(int id)
        {
            var train = await _context.Trains
                .Include(t => t.Wagons)
                .Include(t => t.Trips)
                .FirstOrDefaultAsync(t => t.Id == id);

            if (train == null)
                return NotFound($"Train with ID {id} not found.");

            // 1. Delete Route Templates associated with this train
            var templates = await _context.RouteTemplates.Where(rt => rt.TrainId == id).ToListAsync();
            _context.RouteTemplates.RemoveRange(templates);

            // 2. Delete Trips (and their reservations/tickets via cascade in DB or EF)
            _context.Trips.RemoveRange(train.Trips);

            // 3. Delete Wagons (Clones) assigned to this train
            // Since these are clones specific to this train, we delete them rather than unassigning.
            _context.Wagons.RemoveRange(train.Wagons);

            // 4. Delete the Train
            _context.Trains.Remove(train);

            await _context.SaveChangesAsync();

            return Ok(new { message = $"Train '{train.Name}' and all associated trips, templates, and wagon clones were deleted successfully." });
        }

        // POST: api/admin/stations
        [HttpPost("stations")]
        public async Task<ActionResult<Station>> CreateStation(CreateStationDto dto)
        {
            var station = new Station
            {
                Name = dto.Name,
                Location = dto.Location
            };

            _context.Stations.Add(station);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetStations), new { id = station.Id }, station);
        }

        // GET: api/admin/stations
        [HttpGet("stations")]
        public async Task<ActionResult> GetStations()
        {
            var stations = await _context.Stations.ToListAsync();
            return Ok(stations);
        }

        // POST: api/admin/templates
        [HttpPost("templates")]
        public async Task<ActionResult> CreateRouteTemplate(CreateRouteTemplateDto dto)
        {
            var trainExists = await _context.Trains.AnyAsync(t => t.Id == dto.TrainId);
            if (!trainExists)
            {
                return BadRequest($"Train with ID {dto.TrainId} does not exist.");
            }

            var stationIds = dto.Stops.Select(s => s.StationId).Distinct().ToList();
            var existingStationCount = await _context.Stations.CountAsync(s => stationIds.Contains(s.Id));
            if (existingStationCount != stationIds.Count)
            {
                return BadRequest("One or more StationIds do not exist.");
            }

            var template = new RouteTemplate
            {
                Name = dto.Name,
                TrainId = dto.TrainId
            };

            _context.RouteTemplates.Add(template);
            await _context.SaveChangesAsync();

            foreach (var stopDto in dto.Stops)
            {
                _context.RouteTemplateStops.Add(new RouteTemplateStop
                {
                    RouteTemplateId = template.Id,
                    StationId = stopDto.StationId,
                    ArrivalOffsetMinutes = stopDto.ArrivalOffsetMinutes,
                    DepartureOffsetMinutes = stopDto.DepartureOffsetMinutes,
                    Order = stopDto.Order
                });
            }

            foreach (var ticketDto in dto.Tickets)
            {
                _context.RouteTemplateTickets.Add(new RouteTemplateTicket
                {
                    RouteTemplateId = template.Id,
                    Name = ticketDto.Name,
                    Price = ticketDto.Price
                });
            }

            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetRouteTemplate), new { id = template.Id }, new
            {
                template.Id,
                template.Name,
                template.TrainId,
                Stops = dto.Stops,
                Tickets = dto.Tickets
            });
        }

        // GET: api/admin/templates
        [HttpGet("templates")]
        public async Task<ActionResult> GetRouteTemplates()
        {
            var templates = await _context.RouteTemplates
                .Include(rt => rt.Train)
                    .ThenInclude(t => t.Wagons)
                .Include(rt => rt.Stops)
                    .ThenInclude(s => s.Station)
                .Include(rt => rt.Tickets)
                .Select(rt => new
                {
                    rt.Id,
                    rt.Name,
                    Train = new
                    {
                        rt.Train.Id,
                        rt.Train.TrainNumber,
                        rt.Train.Name,
                        Wagons = rt.Train.Wagons.Select(w => new { w.Number, w.SeatCount })
                    },
                    Stops = rt.Stops.OrderBy(s => s.Order).Select(s => new
                    {
                        s.Station.Name,
                        s.ArrivalOffsetMinutes,
                        s.DepartureOffsetMinutes,
                        s.Order
                    }),
                    Tickets = rt.Tickets.Select(t => new { t.Name, t.Price })
                })
                .ToListAsync();

            return Ok(templates);
        }

        // GET: api/admin/templates/5
        [HttpGet("templates/{id}")]
        public async Task<ActionResult> GetRouteTemplate(int id)
        {
            var template = await _context.RouteTemplates
                .Include(rt => rt.Train)
                    .ThenInclude(t => t.Wagons)
                .Include(rt => rt.Stops)
                    .ThenInclude(s => s.Station)
                .Include(rt => rt.Tickets)
                .FirstOrDefaultAsync(rt => rt.Id == id);

            if (template == null)
            {
                return NotFound($"Route template with ID {id} not found.");
            }

            return Ok(new
            {
                template.Id,
                template.Name,
                Train = new
                {
                    template.Train.Id,
                    template.Train.TrainNumber,
                    template.Train.Name,
                    Wagons = template.Train.Wagons.Select(w => new { w.Number, w.SeatCount })
                },
                Stops = template.Stops.OrderBy(s => s.Order).Select(s => new
                {
                    s.Station.Name,
                    s.StationId,
                    s.ArrivalOffsetMinutes,
                    s.DepartureOffsetMinutes,
                    s.Order
                }),
                Tickets = template.Tickets.Select(t => new { t.Name, t.Price })
            });
        }

        // DELETE: api/admin/templates/5
        [HttpDelete("templates/{id}")]
        public async Task<ActionResult> DeleteRouteTemplate(int id)
        {
            var template = await _context.RouteTemplates.FindAsync(id);

            if (template == null)
            {
                return NotFound($"Route template with ID {id} not found.");
            }

            _context.RouteTemplates.Remove(template);
            await _context.SaveChangesAsync();

            return Ok(new { message = $"Route template '{template.Name}' deleted successfully." });
        }

        // POST: api/admin/trips/from-template
        [HttpPost("trips/from-template")]
        public async Task<ActionResult> CreateTripFromTemplate(CreateTripFromTemplateDto dto)
        {
            var template = await _context.RouteTemplates
                .Include(rt => rt.Stops)
                .Include(rt => rt.Tickets)
                .FirstOrDefaultAsync(rt => rt.Id == dto.RouteTemplateId);

            if (template == null)
            {
                return BadRequest($"Route template with ID {dto.RouteTemplateId} does not exist.");
            }

            // Validate recurrence settings
            if (dto.RecurrenceType == RecurrenceType.EveryXDays && (!dto.RecurrenceIntervalDays.HasValue || dto.RecurrenceIntervalDays < 1))
            {
                return BadRequest("RecurrenceIntervalDays is required and must be >= 1 for EveryXDays recurrence.");
            }

            if (dto.RecurrenceType == RecurrenceType.DaysOfWeek && (dto.RecurrenceDays == null || dto.RecurrenceDays.Count == 0))
            {
                return BadRequest("RecurrenceDays is required for DaysOfWeek recurrence.");
            }

            if (dto.RecurrenceType != RecurrenceType.None && !dto.RecurrenceEndDate.HasValue)
            {
                return BadRequest("RecurrenceEndDate is required for recurring trips.");
            }

            if (dto.RecurrenceEndDate.HasValue && dto.RecurrenceEndDate.Value <= dto.DepartureTime)
            {
                return BadRequest("RecurrenceEndDate must be after DepartureTime.");
            }

            using var transaction = await _context.Database.BeginTransactionAsync();

            var departureUtc = DateTime.SpecifyKind(dto.DepartureTime, DateTimeKind.Utc);
            var recurrenceDaysString = dto.RecurrenceDays != null
                ? string.Join(",", dto.RecurrenceDays)
                : null;

            // Create the first/template trip
            var trip = new Trip
            {
                TrainId = template.TrainId,
                TripDate = departureUtc.Date,
                RouteTemplateId = template.Id,
                RecurrenceType = dto.RecurrenceType,
                RecurrenceIntervalDays = dto.RecurrenceIntervalDays,
                RecurrenceDays = recurrenceDaysString,
                RecurrenceEndDate = dto.RecurrenceEndDate.HasValue
                    ? DateTime.SpecifyKind(dto.RecurrenceEndDate.Value, DateTimeKind.Utc)
                    : null
            };

            _context.Trips.Add(trip);
            await _context.SaveChangesAsync();

            AddStopsAndTicketsFromTemplate(trip.Id, template, departureUtc);
            await _context.SaveChangesAsync();

            // Generate recurring instances
            var childTripIds = new List<int>();
            if (dto.RecurrenceType != RecurrenceType.None)
            {
                var recurringDates = GenerateRecurringDatesFromTemplate(dto);

                foreach (var date in recurringDates)
                {
                    var childTrip = new Trip
                    {
                        TrainId = template.TrainId,
                        TripDate = date.Date,
                        RouteTemplateId = template.Id,
                        RecurrenceType = RecurrenceType.None,
                        ParentTripId = trip.Id
                    };

                    _context.Trips.Add(childTrip);
                    await _context.SaveChangesAsync();

                    // Keep same time-of-day, shift the date
                    var childDeparture = date.Date.Add(departureUtc.TimeOfDay);
                    AddStopsAndTicketsFromTemplate(childTrip.Id, template, childDeparture);
                    childTripIds.Add(childTrip.Id);
                }

                await _context.SaveChangesAsync();
            }

            await transaction.CommitAsync();

            return CreatedAtAction(nameof(TripsController.GetTrip), "Trips", new { id = trip.Id }, new
            {
                trip.Id,
                trip.TrainId,
                trip.TripDate,
                TemplateName = template.Name,
                trip.RecurrenceType,
                trip.RecurrenceIntervalDays,
                trip.RecurrenceDays,
                trip.RecurrenceEndDate,
                GeneratedTripIds = childTripIds
            });
        }

        private void AddStopsAndTicketsFromTemplate(int tripId, RouteTemplate template, DateTime departureUtc)
        {
            foreach (var templateStop in template.Stops)
            {
                _context.Stops.Add(new Stop
                {
                    TripId = tripId,
                    StationId = templateStop.StationId,
                    ArrivalTime = departureUtc.AddMinutes(templateStop.ArrivalOffsetMinutes),
                    DepartureTime = departureUtc.AddMinutes(templateStop.DepartureOffsetMinutes),
                    Order = templateStop.Order
                });
            }

            foreach (var templateTicket in template.Tickets)
            {
                _context.Tickets.Add(new Ticket
                {
                    TripId = tripId,
                    Name = templateTicket.Name,
                    Price = templateTicket.Price
                });
            }
        }

        private static List<DateTime> GenerateRecurringDatesFromTemplate(CreateTripFromTemplateDto dto)
        {
            var dates = new List<DateTime>();
            var startDate = DateTime.SpecifyKind(dto.DepartureTime, DateTimeKind.Utc);
            var endDate = DateTime.SpecifyKind(dto.RecurrenceEndDate!.Value, DateTimeKind.Utc);

            switch (dto.RecurrenceType)
            {
                case RecurrenceType.EveryXDays:
                    var current = startDate.AddDays(dto.RecurrenceIntervalDays!.Value);
                    while (current <= endDate)
                    {
                        dates.Add(current);
                        current = current.AddDays(dto.RecurrenceIntervalDays!.Value);
                    }
                    break;

                case RecurrenceType.DaysOfWeek:
                    var day = startDate.AddDays(1);
                    while (day <= endDate)
                    {
                        if (dto.RecurrenceDays!.Contains(day.DayOfWeek))
                        {
                            dates.Add(day);
                        }
                        day = day.AddDays(1);
                    }
                    break;
            }

            return dates;
        }

        // POST: api/admin/trips
        [HttpPost("trips")]
        public async Task<ActionResult> CreateTrip(CreateTripDto dto)
        {
            // Validate recurrence settings
            if (dto.RecurrenceType == RecurrenceType.EveryXDays && (!dto.RecurrenceIntervalDays.HasValue || dto.RecurrenceIntervalDays < 1))
            {
                return BadRequest("RecurrenceIntervalDays is required and must be >= 1 for EveryXDays recurrence.");
            }

            if (dto.RecurrenceType == RecurrenceType.DaysOfWeek && (dto.RecurrenceDays == null || dto.RecurrenceDays.Count == 0))
            {
                return BadRequest("RecurrenceDays is required for DaysOfWeek recurrence (e.g. [1, 3, 5] for Mon/Wed/Fri).");
            }

            if (dto.RecurrenceType != RecurrenceType.None && !dto.RecurrenceEndDate.HasValue)
            {
                return BadRequest("RecurrenceEndDate is required for recurring trips.");
            }

            if (dto.RecurrenceEndDate.HasValue && dto.RecurrenceEndDate.Value <= dto.TripDate)
            {
                return BadRequest("RecurrenceEndDate must be after TripDate.");
            }

            var trainExists = await _context.Trains.AnyAsync(t => t.Id == dto.TrainId);
            if (!trainExists)
            {
                return BadRequest($"Train with ID {dto.TrainId} does not exist.");
            }

            // Validate all station IDs exist
            var stationIds = dto.Stops.Select(s => s.StationId).Distinct().ToList();
            var existingStationCount = await _context.Stations.CountAsync(s => stationIds.Contains(s.Id));
            if (existingStationCount != stationIds.Count)
            {
                return BadRequest("One or more StationIds do not exist.");
            }

            using var transaction = await _context.Database.BeginTransactionAsync();

            // Create the template/first trip
            var recurrenceDaysString = dto.RecurrenceDays != null
                ? string.Join(",", dto.RecurrenceDays)
                : null;

            var trip = new Trip
            {
                TrainId = dto.TrainId,
                TripDate = DateTime.SpecifyKind(dto.TripDate, DateTimeKind.Utc),
                RecurrenceType = dto.RecurrenceType,
                RecurrenceIntervalDays = dto.RecurrenceIntervalDays,
                RecurrenceDays = recurrenceDaysString,
                RecurrenceEndDate = dto.RecurrenceEndDate.HasValue
                    ? DateTime.SpecifyKind(dto.RecurrenceEndDate.Value, DateTimeKind.Utc)
                    : null
            };

            _context.Trips.Add(trip);
            await _context.SaveChangesAsync();

            AddStopsAndTickets(trip.Id, dto);
            await _context.SaveChangesAsync();

            // Generate recurring instances
            var childTripIds = new List<int>();
            if (dto.RecurrenceType != RecurrenceType.None)
            {
                var recurringDates = GenerateRecurringDates(dto);

                foreach (var date in recurringDates)
                {
                    var childTrip = new Trip
                    {
                        TrainId = dto.TrainId,
                        TripDate = date,
                        RecurrenceType = RecurrenceType.None,
                        ParentTripId = trip.Id
                    };

                    _context.Trips.Add(childTrip);
                    await _context.SaveChangesAsync();

                    AddStopsAndTickets(childTrip.Id, dto, dayOffset: (date - trip.TripDate).Days);
                    childTripIds.Add(childTrip.Id);
                }

                await _context.SaveChangesAsync();
            }

            await transaction.CommitAsync();

            return CreatedAtAction(nameof(TripsController.GetTrip), "Trips", new { id = trip.Id }, new
            {
                trip.Id,
                trip.TrainId,
                trip.TripDate,
                trip.RecurrenceType,
                trip.RecurrenceIntervalDays,
                trip.RecurrenceDays,
                trip.RecurrenceEndDate,
                GeneratedTripIds = childTripIds
            });
        }

        private void AddStopsAndTickets(int tripId, CreateTripDto dto, int dayOffset = 0)
        {
            foreach (var stopDto in dto.Stops)
            {
                var stop = new Stop
                {
                    TripId = tripId,
                    StationId = stopDto.StationId,
                    ArrivalTime = DateTime.SpecifyKind(stopDto.ArrivalTime, DateTimeKind.Utc).AddDays(dayOffset),
                    DepartureTime = DateTime.SpecifyKind(stopDto.DepartureTime, DateTimeKind.Utc).AddDays(dayOffset),
                    Order = stopDto.Order
                };
                _context.Stops.Add(stop);
            }

            foreach (var ticketDto in dto.Tickets)
            {
                var ticket = new Ticket
                {
                    TripId = tripId,
                    Name = ticketDto.Name,
                    Price = ticketDto.Price
                };
                _context.Tickets.Add(ticket);
            }
        }

        private static List<DateTime> GenerateRecurringDates(CreateTripDto dto)
        {
            var dates = new List<DateTime>();
            var startDate = DateTime.SpecifyKind(dto.TripDate, DateTimeKind.Utc);
            var endDate = DateTime.SpecifyKind(dto.RecurrenceEndDate!.Value, DateTimeKind.Utc);

            switch (dto.RecurrenceType)
            {
                case RecurrenceType.EveryXDays:
                    var current = startDate.AddDays(dto.RecurrenceIntervalDays!.Value);
                    while (current <= endDate)
                    {
                        dates.Add(current);
                        current = current.AddDays(dto.RecurrenceIntervalDays!.Value);
                    }
                    break;

                case RecurrenceType.DaysOfWeek:
                    var day = startDate.AddDays(1);
                    while (day <= endDate)
                    {
                        if (dto.RecurrenceDays!.Contains(day.DayOfWeek))
                        {
                            dates.Add(day);
                        }
                        day = day.AddDays(1);
                    }
                    break;
            }

            return dates;
        }

        // DELETE: api/admin/trips/5
        [HttpDelete("trips/{id}")]
        public async Task<ActionResult> CancelTrip(int id)
        {
            var trip = await _context.Trips
                .Include(t => t.Reservations)
                .FirstOrDefaultAsync(t => t.Id == id);

            if (trip == null)
            {
                return NotFound($"Trip with ID {id} not found.");
            }

            if (trip.Reservations.Count != 0)
            {
                return BadRequest($"Cannot cancel trip with existing reservations. There are {trip.Reservations.Count} reservation(s) for this trip.");
            }

            _context.Trips.Remove(trip);
            await _context.SaveChangesAsync();

            return Ok(new { message = $"Trip {id} has been cancelled successfully." });
        }

        private static string? ValidateWagonLayout(int gridColumns, int gridRows, SeatCell[][] seatLayout)
        {
            if (seatLayout.Length != gridRows)
                return $"SeatLayout must have exactly {gridRows} rows (got {seatLayout.Length}).";

            for (int i = 0; i < seatLayout.Length; i++)
            {
                if (seatLayout[i].Length != gridColumns)
                    return $"SeatLayout row {i + 1} must have exactly {gridColumns} columns.";

                foreach (var cell in seatLayout[i])
                {
                    if (cell.Type != 0 && cell.Type != 1)
                        return "SeatLayout cell type must be 0 (empty) or 1 (seat).";

                    if (cell.Rotation != 0 && cell.Rotation != 90 && cell.Rotation != 180 && cell.Rotation != 270)
                        return "SeatLayout cell rotation must be 0, 90, 180, or 270.";
                }
            }

            var seatCount = seatLayout.Sum(row => row.Count(cell => cell.Type == 1));
            if (seatCount == 0)
                return "SeatLayout must contain at least one seat.";

            return null;
        }


        // GET: api/admin/trips/archived
        [HttpGet("trips/archive")]
        public async Task<ActionResult> GetArchivedTrips(
    [FromQuery] DateTime? from = null,
    [FromQuery] DateTime? to = null)
        {
            var query = _context.ArchivedTrips
                .Include(t => t.Stops)
                .Include(t => t.Tickets)
                .Include(t => t.Reservations)
                .AsQueryable();

            if (from.HasValue)
            {
                var fromUtc = DateTime.SpecifyKind(from.Value, DateTimeKind.Utc);
                query = query.Where(t => t.TripDate >= fromUtc);
            }

            if (to.HasValue)
            {
                var toUtc = DateTime.SpecifyKind(to.Value.AddDays(1), DateTimeKind.Utc);
                query = query.Where(t => t.TripDate < toUtc);
            }

            var trips = await query
                .OrderByDescending(t => t.TripDate)
                .Select(t => new
                {
                    t.Id,
                    t.OriginalId,
                    t.TrainId,
                    t.TripDate,
                    t.ArchivedAt,
                    Stops = t.Stops.OrderBy(s => s.Order).Select(s => new
                    {
                        s.StationId,
                        s.ArrivalTime,
                        s.DepartureTime,
                        s.Order
                    }),
                    Tickets = t.Tickets.Select(tk => new { tk.Name, tk.Price }),
                    TotalReservations = t.Reservations.Count
                })
                .ToListAsync();

            return Ok(trips);
        }

        // GET: api/admin/trips/archived/5
        [HttpGet("trips/archive/{id}")]
        public async Task<ActionResult> GetArchivedTrip(int id)
        {
            var trip = await _context.ArchivedTrips
                .Include(t => t.Stops)
                .Include(t => t.Tickets)
                .Include(t => t.Reservations)
                .FirstOrDefaultAsync(t => t.OriginalId == id);

            if (trip == null)
                return NotFound($"Archived trip with original ID {id} not found.");

            return Ok(new
            {
                trip.Id,
                trip.OriginalId,
                trip.TrainId,
                trip.TripDate,
                trip.ArchivedAt,
                Stops = trip.Stops.OrderBy(s => s.Order).Select(s => new
                {
                    s.StationId,
                    s.ArrivalTime,
                    s.DepartureTime,
                    s.Order
                }),
                Tickets = trip.Tickets.Select(tk => new
                {
                    tk.Name,
                    tk.Price
                }),
                Reservations = trip.Reservations.Select(r => new
                {
                    r.OriginalId,
                    r.PassengerName,
                    r.PassengerEmail,
                    r.PassengerPhone,
                    r.Price,
                    r.ReservationCode,
                    r.IsPaid,
                    r.WagonNumber,
                    r.SeatRow,
                    r.SeatColumn,
                    r.ReservedAt
                })
            });
        }

        // GET: api/admin/reservations/archived/code/{code}
        [HttpGet("reservations/archive/code/{code}")]
        public async Task<ActionResult> GetArchivedReservationByCode(string code)
        {
            var reservation = await _context.ArchivedReservations
                .Include(r => r.ArchivedTrip)
                .FirstOrDefaultAsync(r => r.ReservationCode == code);

            if (reservation == null)
                return NotFound($"Archived reservation with code {code} not found.");

            return Ok(new
            {
                reservation.OriginalId,
                reservation.PassengerName,
                reservation.PassengerEmail,
                reservation.PassengerPhone,
                reservation.Price,
                reservation.ReservationCode,
                reservation.IsPaid,
                reservation.WagonNumber,
                reservation.SeatRow,
                reservation.SeatColumn,
                reservation.ReservedAt,
                Trip = new
                {
                    reservation.ArchivedTrip.OriginalId,
                    reservation.ArchivedTrip.TripDate,
                    reservation.ArchivedTrip.ArchivedAt
                }
            });
        }

    }

    public class CreateTrainDto
    {
        [Required]
        [MinLength(1, ErrorMessage = "TrainNumber is required")]
        public string TrainNumber { get; set; } = string.Empty;

        [Required]
        [MinLength(1, ErrorMessage = "Name is required")]
        public string Name { get; set; } = string.Empty;
    }

    public class UpdateTrainDto
    {
        [MinLength(1, ErrorMessage = "TrainNumber cannot be empty")]
        public string? TrainNumber { get; set; }

        [MinLength(1, ErrorMessage = "Name cannot be empty")]
        public string? Name { get; set; }
    }

    public class CreateWagonDto
    {
        [Required]
        [Range(1, int.MaxValue, ErrorMessage = "Wagon number must be greater than 0")]
        public int Number { get; set; }

        [Required]
        [MinLength(1, ErrorMessage = "Name is required")]
        public string Name { get; set; } = string.Empty;

        [Required]
        [Range(1, 20, ErrorMessage = "GridColumns (X width) must be between 1 and 20")]
        public int GridColumns { get; set; }

        [Required]
        [Range(1, 50, ErrorMessage = "GridRows (Y height) must be between 1 and 50")]
        public int GridRows { get; set; }

        [Required]
        public SeatCell[][] SeatLayout { get; set; } = [];

        public bool? InheritFromTemplate { get; set; }
    }

    public class AddWagonClonesDto
    {
        [Required]
        public List<int> WagonIds { get; set; } = new();
    }

    public class CreateTripDto
    {
        [Required]
        [Range(1, int.MaxValue, ErrorMessage = "TrainId must be greater than 0")]
        public int TrainId { get; set; }

        [Required]
        public DateTime TripDate { get; set; }

        public List<CreateStopDto> Stops { get; set; } = new();
        public List<CreateTicketDto> Tickets { get; set; } = new();

        // Recurrence (optional)
        public RecurrenceType RecurrenceType { get; set; } = RecurrenceType.None;

        [Range(1, 365, ErrorMessage = "RecurrenceIntervalDays must be between 1 and 365")]
        public int? RecurrenceIntervalDays { get; set; }

        public List<DayOfWeek>? RecurrenceDays { get; set; }

        public DateTime? RecurrenceEndDate { get; set; }
    }

    public class CreateStopDto
    {
        [Required]
        [Range(1, int.MaxValue, ErrorMessage = "StationId must be greater than 0")]
        public int StationId { get; set; }

        [Required]
        public DateTime ArrivalTime { get; set; }

        [Required]
        public DateTime DepartureTime { get; set; }

        [Required]
        [Range(0, int.MaxValue)]
        public int Order { get; set; }
    }

    public class CreateStationDto
    {
        [Required]
        [MinLength(1, ErrorMessage = "Station name is required")]
        public string Name { get; set; } = string.Empty;

        public string? Location { get; set; }
    }

    public class CreateTicketDto
    {
        [Required]
        [MinLength(1, ErrorMessage = "Ticket name is required")]
        public string Name { get; set; } = string.Empty;

        [Required]
        [Range(0.01, double.MaxValue, ErrorMessage = "Price must be greater than 0")]
        public decimal Price { get; set; }
    }

    public class CreateUserDto
    {
        [Required]
        [MinLength(3, ErrorMessage = "Username must be at least 3 characters")]
        public string Username { get; set; } = string.Empty;

        [Required]
        [MinLength(6, ErrorMessage = "Password must be at least 6 characters")]
        public string Password { get; set; } = string.Empty;

        [Required]
        [RegularExpression("^(Admin|Cashier|Conductor)$", ErrorMessage = "Role must be Admin, Cashier, or Conductor")]
        public string Role { get; set; } = "Cashier";
    }

    public class UpdateUserDto
    {
        [MinLength(3, ErrorMessage = "Username must be at least 3 characters")]
        public string? Username { get; set; }

        [MinLength(6, ErrorMessage = "Password must be at least 6 characters")]
        public string? Password { get; set; }

        [RegularExpression("^(Admin|Cashier|Conductor)$", ErrorMessage = "Role must be Admin, Cashier, or Conductor")]
        public string? Role { get; set; }
    }

    public class ChangeRoleDto
    {
        [Required]
        [RegularExpression("^(Admin|Cashier|Conductor)$", ErrorMessage = "Role must be Admin, Cashier, or Conductor")]
        public string Role { get; set; } = string.Empty;
    }

    public class CreateRouteTemplateDto
    {
        [Required]
        [MinLength(1, ErrorMessage = "Template name is required")]
        public string Name { get; set; } = string.Empty;

        [Required]
        [Range(1, int.MaxValue, ErrorMessage = "TrainId must be greater than 0")]
        public int TrainId { get; set; }

        public List<CreateRouteTemplateStopDto> Stops { get; set; } = new();
        public List<CreateTicketDto> Tickets { get; set; } = new();
    }

    public class CreateRouteTemplateStopDto
    {
        [Required]
        [Range(1, int.MaxValue, ErrorMessage = "StationId must be greater than 0")]
        public int StationId { get; set; }

        [Required]
        [Range(0, int.MaxValue)]
        public int ArrivalOffsetMinutes { get; set; }

        [Required]
        [Range(0, int.MaxValue)]
        public int DepartureOffsetMinutes { get; set; }

        [Required]
        [Range(0, int.MaxValue)]
        public int Order { get; set; }
    }

    public class CreateTripFromTemplateDto
    {
        [Required]
        [Range(1, int.MaxValue, ErrorMessage = "RouteTemplateId must be greater than 0")]
        public int RouteTemplateId { get; set; }

        [Required]
        public DateTime DepartureTime { get; set; }

        // Recurrence (optional)
        public RecurrenceType RecurrenceType { get; set; } = RecurrenceType.None;

        [Range(1, 365, ErrorMessage = "RecurrenceIntervalDays must be between 1 and 365")]
        public int? RecurrenceIntervalDays { get; set; }

        public List<DayOfWeek>? RecurrenceDays { get; set; }

        public DateTime? RecurrenceEndDate { get; set; }
    }



}