using FlightReservationSystem.DataAccess.Contexts;
using FlightReservationSystem.Entity.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FlightReservationSystem.DataAccess.Configurations;

public class AircraftConfiguration : IEntityTypeConfiguration<Aircraft>
{
    public void Configure(EntityTypeBuilder<Aircraft> builder)
    {
        builder.HasKey(a => a.Id);
        builder.Property(a => a.Model).IsRequired();
        builder.Property(a => a.RegistrationNumber).IsRequired();
        builder.HasIndex(a => a.RegistrationNumber).IsUnique();
        builder.Property(a => a.Capacity).IsRequired();
        builder.Property(a => a.BusinessClassSeats).IsRequired();
        builder.Property(a => a.EconomyClassSeats).IsRequired();
        builder.Property(a => a.Status).IsRequired();
        builder.Property(a => a.CreatedDate).IsRequired();
        builder.Property(a => a.UpdatedDate);

        builder.HasMany(a => a.Flights)
               .WithOne(f => f.Aircraft)
               .HasForeignKey(f => f.AircraftId)
               .OnDelete(DeleteBehavior.Cascade);
    }
}
