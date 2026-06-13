using GreenCarWash.Models.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GreenCarWash.Data.Configurations;

public class BookingAddOnConfiguration : IEntityTypeConfiguration<BookingAddOn>
{
    public void Configure(EntityTypeBuilder<BookingAddOn> builder)
    {
        // Composite primary key — combination of both FKs must be unique
        builder.HasKey(ba => new { ba.BookingId, ba.AddOnId });

        builder.HasOne(ba => ba.Booking)
               .WithMany(b => b.BookingAddOns)
               .HasForeignKey(ba => ba.BookingId)
               .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(ba => ba.AddOn)
               .WithMany(a => a.BookingAddOns)
               .HasForeignKey(ba => ba.AddOnId)
               .OnDelete(DeleteBehavior.Restrict);
    }
}
