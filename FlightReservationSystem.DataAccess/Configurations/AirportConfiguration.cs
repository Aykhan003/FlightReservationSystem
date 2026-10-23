using FlightReservationSystem.Entity.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FlightReservationSystem.DataAccess.Configurations;

public class AirportConfiguration : IEntityTypeConfiguration<Airport>
{
    public void Configure(EntityTypeBuilder<Airport> builder)
    {
        builder.HasKey(a => a.Id);
        builder.Property(a => a.Name).IsRequired();
        builder.Property(a => a.Code).HasMaxLength(5).IsRequired();
        builder.HasIndex(a => a.Code).IsUnique();
        builder.Property(a => a.City).HasMaxLength(200).IsRequired();
        builder.Property(a => a.Country).HasMaxLength(200).IsRequired();
        builder.Property(a => a.CreatedDate).IsRequired();
        builder.Property(a => a.UpdatedDate);

        builder.HasMany(a => a.DepartureFlights)
               .WithOne(f => f.DepartureAirport)
               .HasForeignKey(f => f.DepartureAirportId)
               .OnDelete(DeleteBehavior.Restrict);

        builder.HasMany(a => a.ArrivalFlights)
               .WithOne(f => f.ArrivalAirport)
               .HasForeignKey(f => f.ArrivalAirportId)
               .OnDelete(DeleteBehavior.Restrict);
    }
}
