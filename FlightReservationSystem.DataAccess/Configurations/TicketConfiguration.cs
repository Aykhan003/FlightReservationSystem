using FlightReservationSystem.Entity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FlightReservationSystem.DataAccess.Configurations;

public class TicketConfiguration : IEntityTypeConfiguration<Ticket>
{
    public void Configure(EntityTypeBuilder<Ticket> builder)
    {
        builder.HasKey(t => t.Id);
        builder.Property(t => t.ReservationId).IsRequired();
        builder.Property(t => t.FlightId).IsRequired();
        builder.Property(t => t.SeatNumber).HasMaxLength(10).IsRequired();
        builder.Property(t => t.BasePrice).HasPrecision(18, 2).IsRequired();
        builder.Property(t => t.FinalPrice).HasPrecision(18, 2).IsRequired();
        builder.Property(t => t.ClassType).IsRequired();
        builder.Property(t => t.Status).IsRequired();
        builder.Property(t => t.CreatedDate).IsRequired();
        builder.Property(t => t.UpdatedDate);

        builder.HasOne(t => t.Reservation)
               .WithMany(r => r.Tickets)
               .HasForeignKey(t => t.ReservationId)
               .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(t => t.Flight)
               .WithMany()
               .HasForeignKey(t => t.FlightId)
               .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(t => t.FlightId);

        // The same seat cannot be held by two non-cancelled tickets on the same flight
        // (TicketStatus.Cancelled = 2, so cancelled seats become available again).
        builder.HasIndex(t => new { t.FlightId, t.SeatNumber })
               .IsUnique()
               .HasFilter("[Status] <> 2");
    }
}
