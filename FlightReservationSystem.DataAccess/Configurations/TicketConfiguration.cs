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
        builder.Property(t => t.SeatNumber).HasMaxLength(10).IsRequired();
        builder.Property(t => t.BasePrice).IsRequired();
        builder.Property(t => t.FinalPrice).IsRequired();
        builder.Property(t => t.ClassType).IsRequired();
        builder.Property(t => t.Status).IsRequired();
        builder.Property(t => t.CreatedDate).IsRequired();
        builder.Property(t => t.UpdatedDate);

        builder.HasOne(t => t.Reservation)
               .WithMany(r => r.Tickets)
               .HasForeignKey(t => t.ReservationId)
               .OnDelete(DeleteBehavior.Cascade);
    }
}
