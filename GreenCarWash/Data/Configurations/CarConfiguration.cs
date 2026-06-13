using GreenCarWash.Models.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GreenCarWash.Data.Configurations;

public class CarConfiguration : IEntityTypeConfiguration<Car>
{
    public void Configure(EntityTypeBuilder<Car> builder)
    {
        builder.HasKey(c => c.CarId);
        builder.Property(c => c.Make).HasMaxLength(100).IsRequired();
        builder.Property(c => c.Model).HasMaxLength(100).IsRequired();
        builder.Property(c => c.LicensePlate).HasMaxLength(20).IsRequired();
        builder.Property(c => c.CarImageUrl).HasMaxLength(500);

        // No two cars can have the same license plate
        builder.HasIndex(c => c.LicensePlate).IsUnique();

        builder.HasOne(c => c.Customer)
               .WithMany(u => u.Cars)
               .HasForeignKey(c => c.CustomerId)
               .OnDelete(DeleteBehavior.Restrict);
    }
}
