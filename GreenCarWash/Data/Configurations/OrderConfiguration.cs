using GreenCarWash.Models.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GreenCarWash.Data.Configurations;

public class OrderConfiguration : IEntityTypeConfiguration<Order>
{
    public void Configure(EntityTypeBuilder<Order> builder)
    {
        builder.HasKey(o => o.OrderId);
        builder.Property(o => o.Status).HasMaxLength(20).IsRequired();
        builder.Property(o => o.AdminNotes).HasMaxLength(1000);

        // UNIQUE — each booking has exactly one order
        builder.HasIndex(o => o.BookingId).IsUnique();

        builder.HasOne(o => o.Booking)
               .WithOne(b => b.Order)
               .HasForeignKey<Order>(o => o.BookingId)
               .OnDelete(DeleteBehavior.Cascade);
    }
}
