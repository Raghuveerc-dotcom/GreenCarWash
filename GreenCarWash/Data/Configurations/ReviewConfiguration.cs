using GreenCarWash.Models.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GreenCarWash.Data.Configurations;

public class ReviewConfiguration : IEntityTypeConfiguration<Review>
{
    public void Configure(EntityTypeBuilder<Review> builder)
    {
        builder.HasKey(r => r.ReviewId);
        builder.Property(r => r.Rating).HasColumnType("tinyint");
        builder.Property(r => r.Comments).HasMaxLength(2000);
        builder.Property(r => r.ReviewerRole).HasMaxLength(20);

        // Prevent duplicate reviews: one review per person per booking
        builder.HasIndex(r => new { r.BookingId, r.ReviewerId }).IsUnique();

        builder.HasOne(r => r.Booking)
               .WithMany(b => b.Reviews)
               .HasForeignKey(r => r.BookingId)
               .OnDelete(DeleteBehavior.Restrict);

        // Reviewer and Reviewee both reference ApplicationUser
        // Must use explicit FK names to avoid EF ambiguity
        builder.HasOne(r => r.Reviewer)
               .WithMany()
               .HasForeignKey(r => r.ReviewerId)
               .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(r => r.Reviewee)
               .WithMany()
               .HasForeignKey(r => r.RevieweeId)
               .OnDelete(DeleteBehavior.Restrict);
    }
}
