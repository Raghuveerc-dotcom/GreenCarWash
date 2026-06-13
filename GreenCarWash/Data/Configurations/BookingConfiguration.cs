using GreenCarWash.Models.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GreenCarWash.Data.Configurations;

public class BookingConfiguration : IEntityTypeConfiguration<Booking>
{
    public void Configure(EntityTypeBuilder<Booking> builder)
    {
        builder.HasKey(b => b.BookingId);

        builder.Property(b => b.Status)
               .HasConversion<string>().HasMaxLength(20);
        builder.Property(b => b.BookingType)
               .HasConversion<string>().HasMaxLength(20);

        builder.Property(b => b.ServiceAddress).HasMaxLength(500).IsRequired();
        builder.Property(b => b.TotalAmount).HasPrecision(10, 2);
        builder.Property(b => b.DiscountAmount).HasPrecision(10, 2).HasDefaultValue(0m);
        builder.Property(b => b.FinalAmount).HasPrecision(10, 2);
        builder.Property(b => b.Latitude).HasPrecision(9, 6);
        builder.Property(b => b.Longitude).HasPrecision(9, 6);
        builder.Property(b => b.CustomerNotes).HasMaxLength(1000);

        // Customer FK
        builder.HasOne(b => b.Customer)
               .WithMany(u => u.CustomerBookings)
               .HasForeignKey(b => b.CustomerId)
               .OnDelete(DeleteBehavior.NoAction);

        // Washer FK — nullable
        builder.HasOne(b => b.Washer)
               .WithMany(u => u.WasherBookings)
               .HasForeignKey(b => b.WasherId)
               .IsRequired(false)
               .OnDelete(DeleteBehavior.NoAction);

        // Car FK
        builder.HasOne(b => b.Car)
               .WithMany()
               .HasForeignKey(b => b.CarId)
               .OnDelete(DeleteBehavior.NoAction);

        // ServicePlan FK
        builder.HasOne(b => b.ServicePlan)
               .WithMany()
               .HasForeignKey(b => b.ServicePlanId)
               .OnDelete(DeleteBehavior.NoAction);

        // PromoCode FK — optional
        builder.HasOne(b => b.PromoCode)
               .WithMany(pc => pc.Bookings)
               .HasForeignKey(b => b.PromoCodeId)
               .IsRequired(false)
               .OnDelete(DeleteBehavior.NoAction);

        // BookingAddOn join table — use BookingAddOns navigation, NOT AddOns
        builder.HasMany(b => b.BookingAddOns)
               .WithOne(ba => ba.Booking)
               .HasForeignKey(ba => ba.BookingId)
               .OnDelete(DeleteBehavior.Cascade);

        // Indexes
        builder.HasIndex(b => b.CustomerId);
        builder.HasIndex(b => b.WasherId);
        builder.HasIndex(b => b.Status);
        builder.HasIndex(b => b.ScheduledAt);
    }
}
