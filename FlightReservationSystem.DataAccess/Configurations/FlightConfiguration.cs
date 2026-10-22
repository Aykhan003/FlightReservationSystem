using FlightReservationSystem.Entity.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FlightReservationSystem.DataAccess.Configurations;

public class FlightConfiguration : IEntityTypeConfiguration<Flight>
{
    public void Configure(EntityTypeBuilder<Flight> builder)
    {
        builder.HasKey(f => f.Id);
        builder.Property(f => f.FlightNumber).IsRequired();
        builder.HasIndex(f => f.FlightNumber).IsUnique();
        builder.Property(f => f.AircraftId).IsRequired();
        builder.Property(f => f.DepartureAirportId).IsRequired();
        builder.Property(f => f.ArrivalAirportId).IsRequired();
        builder.Property(f => f.DepartureTime).IsRequired();
        builder.Property(f => f.ArrivalTime).IsRequired();
        builder.Property(f => f.Status).IsRequired();
        builder.Property(f => f.CreatedDate).IsRequired();
        builder.Property(f => f.UpdatedDate);

        builder.HasOne(f => f.Aircraft)
               .WithMany(a => a.Flights)
               .HasForeignKey(f => f.AircraftId)
               .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(f => f.DepartureAirport)
                .WithMany(a => a.DepartureFlights)
                .HasForeignKey(f => f.DepartureAirportId)
                .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(f => f.ArrivalAirport)
                .WithMany(a => a.ArrivalFlights)
                .HasForeignKey(f => f.ArrivalAirportId)
                .OnDelete(DeleteBehavior.Restrict);

        builder.HasMany(f => f.Reservations)
               .WithOne(r => r.Flight)
               .HasForeignKey(r => r.FlightId)
               .OnDelete(DeleteBehavior.Restrict);

        builder.HasMany(f => f.FlightPriceRules)
               .WithOne(fpr => fpr.Flight)
               .HasForeignKey(fpr => fpr.FlightId)
               .OnDelete(DeleteBehavior.Restrict);
    }
}
