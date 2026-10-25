using FlightReservationSystem.Entity.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FlightReservationSystem.DataAccess.Configurations;

public class FlightPriceRuleConfiguration : IEntityTypeConfiguration<FlightPriceRule>
{
    public void Configure(EntityTypeBuilder<FlightPriceRule> builder)
    {
        builder.HasKey(f => f.Id);
        builder.Property(f => f.FlightId).IsRequired();
        builder.Property(f => f.BasePrice).HasPrecision(18, 2).IsRequired();
        builder.Property(f => f.AvailableSeatLimit).IsRequired();
        builder.Property(f => f.DiscountPercentage).HasPrecision(5, 2).IsRequired();
        builder.Property(f => f.ClassType).IsRequired();
        builder.Property(f => f.CreatedDate).IsRequired();
        builder.Property(f => f.UpdatedDate);

        builder.HasOne(f => f.Flight)
               .WithMany(f => f.FlightPriceRules)
               .HasForeignKey(f => f.FlightId)
               .OnDelete(DeleteBehavior.Cascade);
    }
}
