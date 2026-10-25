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
        builder.Property(a => a.Model).HasMaxLength(100).IsRequired();
        builder.Property(a => a.RegistrationNumber).HasMaxLength(20).IsRequired();
        builder.HasIndex(a => a.RegistrationNumber).IsUnique();
        builder.Property(a => a.Capacity).IsRequired();
        builder.Property(a => a.BusinessClassSeats).IsRequired();
        builder.Property(a => a.EconomyClassSeats).IsRequired();
        builder.Property(a => a.Status).IsRequired();
        builder.Property(a => a.CreatedDate).IsRequired();
        builder.Property(a => a.UpdatedDate);
    }
}
