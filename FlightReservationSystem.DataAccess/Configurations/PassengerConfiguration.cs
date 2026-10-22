using FlightReservationSystem.Entity.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FlightReservationSystem.DataAccess.Configurations;

public class PassengerConfiguration : IEntityTypeConfiguration<Passenger>
{
    public void Configure(EntityTypeBuilder<Passenger> builder)
    {
        builder.HasKey(p => p.Id);
        builder.Property(p => p.FullName).HasMaxLength(200).IsRequired();
        builder.Property(p => p.PassportNumber).HasMaxLength(20).IsRequired();
        builder.HasIndex(p => p.PassportNumber).IsUnique();
        builder.Property(p => p.Email).HasMaxLength(200).IsRequired();
        builder.HasIndex(p => p.Email).IsUnique();
        builder.Property(p => p.PhoneNumber).HasMaxLength(20).IsRequired();
        builder.HasIndex(p => p.PhoneNumber).IsUnique();
        builder.Property(p => p.DateOfBirth).IsRequired();
        builder.Property(p => p.CreatedDate).IsRequired();
        builder.Property(p => p.UpdatedDate);

        builder.HasMany(p => p.Reservations)
               .WithOne(r => r.Passenger)
               .HasForeignKey(r => r.PassengerId)
               .OnDelete(DeleteBehavior.Restrict);
    }
}
