using FlightReservationSystem.Entity;
using FlightReservationSystem.Entity.Models;
using Microsoft.EntityFrameworkCore;

namespace FlightReservationSystem.DataAccess.Contexts;

public class FlightReservationSystemDbContext : DbContext
{
    override protected void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        optionsBuilder.UseSqlServer("Server=localhost;Database=FlightReservationSystemDb;Trusted_Connection=True;TrustServerCertificate=true;");
        base.OnConfiguring(optionsBuilder);
    }

    override protected void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(FlightReservationSystemDbContext).Assembly);
        base.OnModelCreating(modelBuilder);
    }

    public DbSet<Passenger> Passengers { get; set; } = null!;
    public DbSet<Flight> Flights { get; set; } = null!;
    public DbSet<Reservation> Reservations { get; set; } = null!;
    public DbSet<Aircraft> Aircrafts { get; set; } = null!;
    public DbSet<Airport> Airports { get; set; } = null!;
    public DbSet<Ticket> Tickets { get; set; } = null!;
    public DbSet<FlightPriceRule> FlightPriceRules { get; set; } = null!;
}
