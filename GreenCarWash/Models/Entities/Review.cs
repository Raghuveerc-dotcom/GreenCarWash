using System.ComponentModel.DataAnnotations;

namespace GreenCarWash.Models.Entities;

public class Review
{
    public int ReviewId { get; set; }
    public int BookingId { get; set; }

    // Who wrote the review (Customer or Washer)
    [Required]
    public string ReviewerId { get; set; } = string.Empty;

    // Who the review is about (opposite party)
    [Required]
    public string RevieweeId { get; set; } = string.Empty;

    // ReviewerRole tells us which direction: Customer reviewing Washer, or vice versa
    [Required, MaxLength(20)]
    public string ReviewerRole { get; set; } = string.Empty;

    // 1-5 stars — TINYINT in DB
    public byte Rating { get; set; }

    [MaxLength(2000)]
    public string? Comments { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public Booking Booking { get; set; } = null!;
    public ApplicationUser Reviewer { get; set; } = null!;
    public ApplicationUser Reviewee { get; set; } = null!;
}
