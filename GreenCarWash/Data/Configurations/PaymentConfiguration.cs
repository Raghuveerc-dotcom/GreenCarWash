using GreenCarWash.Models.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GreenCarWash.Data.Configurations;

public class PaymentConfiguration : IEntityTypeConfiguration<Payment>
{
    public void Configure(EntityTypeBuilder<Payment> builder)
    {
        builder.HasKey(p => p.PaymentId);
        builder.Property(p => p.Status).HasConversion<string>().HasMaxLength(20);
        builder.Property(p => p.Amount).HasPrecision(10, 2);
        builder.Property(p => p.SimulatedGateway).HasMaxLength(100);
        builder.Property(p => p.MockTransactionId).HasMaxLength(200);
        builder.Property(p => p.RazorpayOrderId).HasMaxLength(100);
        builder.Property(p => p.RazorpayPaymentId).HasMaxLength(100);
        builder.Property(p => p.PaymentLinkUrl).HasMaxLength(500);

        builder.HasIndex(p => p.BookingId).IsUnique();

        builder.HasOne(p => p.Booking)
               .WithOne(b => b.Payment)
               .HasForeignKey<Payment>(p => p.BookingId)
               .OnDelete(DeleteBehavior.Cascade);
    }
}
