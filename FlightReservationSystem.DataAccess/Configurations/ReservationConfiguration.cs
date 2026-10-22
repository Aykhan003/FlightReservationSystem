using FlightReservationSystem.Entity.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FlightReservationSystem.DataAccess.Configurations;

public class ReservationConfiguration : IEntityTypeConfiguration<Reservation>
{
    public void Configure(EntityTypeBuilder<Reservation> builder)
    {
        builder.HasKey(r => r.Id);
        builder.Property(r => r.PassengerId).IsRequired();
        builder.Property(r => r.ReservationCode).HasMaxLength(20).IsRequired();
        builder.HasIndex(r => r.ReservationCode).IsUnique();
        builder.Property(r => r.FlightId).IsRequired();
        builder.Property(r => r.ReservationDate).IsRequired();
        builder.Property(r => r.CancelReason).HasMaxLength(500);
        builder.Property(r => r.Status).IsRequired();
        builder.Property(r => r.TotalPrice).IsRequired();
        builder.Property(r => r.CreatedDate).IsRequired();
        builder.Property(r => r.UpdatedDate);

        builder.HasOne(r => r.Passenger)
               .WithMany(p => p.Reservations)
               .HasForeignKey(r => r.PassengerId)
               .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(r => r.Flight)
               .WithMany(f => f.Reservations)
               .HasForeignKey(r => r.FlightId)
               .OnDelete(DeleteBehavior.Restrict);

        builder.HasMany(r => r.Tickets)
                .WithOne(t => t.Reservation)
                .HasForeignKey(t => t.ReservationId)
                .OnDelete(DeleteBehavior.Cascade);
    }
}
