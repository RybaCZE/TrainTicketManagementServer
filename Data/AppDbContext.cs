using Microsoft.EntityFrameworkCore;
using TicketManagement.Models;

namespace TicketManagement.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }


        public DbSet<Train> Trains { get; set; }
        public DbSet<Wagon> Wagons { get; set; }
        public DbSet<Trip> Trips { get; set; }
        public DbSet<Stop> Stops { get; set; }
        public DbSet<Station> Stations { get; set; }
        public DbSet<Ticket> Tickets { get; set; }
        public DbSet<Reservation> Reservations { get; set; }
        public DbSet<User> Users { get; set; }
        public DbSet<RouteTemplate> RouteTemplates { get; set; }
        public DbSet<RouteTemplateStop> RouteTemplateStops { get; set; }
        public DbSet<RouteTemplateTicket> RouteTemplateTickets { get; set; }

        public DbSet<ArchivedTrip> ArchivedTrips { get; set; }
        public DbSet<ArchivedStop> ArchivedStops { get; set; }
        public DbSet<ArchivedTicket> ArchivedTickets { get; set; }
        public DbSet<ArchivedReservation> ArchivedReservations { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Configure relationships
            modelBuilder.Entity<Wagon>()
                .HasOne(w => w.Train)
                .WithMany(t => t.Wagons)
                .HasForeignKey(w => w.TrainId)
                .OnDelete(DeleteBehavior.SetNull);

            modelBuilder.Entity<Wagon>()
                .Ignore(w => w.SeatCount);

            modelBuilder.Entity<Wagon>()
                .Property(w => w.SeatLayout)
                .HasColumnType("jsonb");

            modelBuilder.Entity<Trip>()
                .HasOne(t => t.Train)
                .WithMany(tr => tr.Trips)
                .HasForeignKey(t => t.TrainId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Trip>()
                .HasOne(t => t.ParentTrip)
                .WithMany(t => t.ChildTrips)
                .HasForeignKey(t => t.ParentTripId)
                .OnDelete(DeleteBehavior.SetNull);

            modelBuilder.Entity<Stop>()
                .HasOne(s => s.Trip)
                .WithMany(t => t.Stops)
                .HasForeignKey(s => s.TripId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Stop>()
                .HasOne(s => s.Station)
                .WithMany(st => st.Stops)
                .HasForeignKey(s => s.StationId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Ticket>()
                .HasOne(tk => tk.Trip)
                .WithMany(t => t.Tickets)
                .HasForeignKey(tk => tk.TripId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Reservation>()
                .HasOne(r => r.Trip)
                .WithMany(t => t.Reservations)
                .HasForeignKey(r => r.TripId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<RouteTemplate>()
                .HasOne(rt => rt.Train)
                .WithMany()
                .HasForeignKey(rt => rt.TrainId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<RouteTemplateStop>()
                .HasOne(s => s.RouteTemplate)
                .WithMany(rt => rt.Stops)
                .HasForeignKey(s => s.RouteTemplateId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<RouteTemplateStop>()
                .HasOne(s => s.Station)
                .WithMany()
                .HasForeignKey(s => s.StationId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<RouteTemplateTicket>()
                .HasOne(t => t.RouteTemplate)
                .WithMany(rt => rt.Tickets)
                .HasForeignKey(t => t.RouteTemplateId)
                .OnDelete(DeleteBehavior.Cascade);

            // Seed ONLY admin users for authentication
            modelBuilder.Entity<User>().HasData(
                new User
                {
                    Id = 1,
                    Username = "admin",
                    PasswordHash = "$2a$11$3/taBzvO4h9IeDn8p8NXaObRdWjblvMKHz0k9RQubKXzwgFBrJOiy",
                    Role = "Admin"
                }
            );

        }
    }
}