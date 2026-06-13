using System.ComponentModel.DataAnnotations;
using GreenCarWash.Models.Enums;

namespace GreenCarWash.Models.Entities;

public class Booking
{
    public int BookingId { get; set; }

    // Who is the customer — FK to ApplicationUser
    [Required]
    public string CustomerId { get; set; } = string.Empty;

    // Who is the washer — NULL until a washer accepts
    public string? WasherId { get; set; }

    public int CarId { get; set; }
    public int ServicePlanId { get; set; }
    public int? PromoCodeId { get; set; }  // null if no promo applied

    [Required, MaxLength(500)]
    public string ServiceAddress { get; set; } = string.Empty;

    public decimal? Latitude { get; set; }
    public decimal? Longitude { get; set; }

    // null = Wash Now; has value = Schedule Later
    public DateTime? ScheduledAt { get; set; }

    // Stored as string in DB for readability (configured in Fluent API)
    public BookingStatus Status { get; set; } = BookingStatus.Pending;
    public BookingType BookingType { get; set; }

    public decimal TotalAmount { get; set; }     // before discount
    public decimal DiscountAmount { get; set; } = 0m;
    public decimal FinalAmount { get; set; }     // TotalAmount - DiscountAmount

    [MaxLength(1000)]
    public string? CustomerNotes { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; set; }

    // ── Navigation Properties ──────────────────────────────────────────
    public ApplicationUser Customer { get; set; } = null!;
    public ApplicationUser? Washer { get; set; }
    public Car Car { get; set; } = null!;
    public ServicePlan ServicePlan { get; set; } = null!;
    public PromoCode? PromoCode { get; set; }
    public ICollection<BookingAddOn> BookingAddOns { get; set; } = new List<BookingAddOn>();
    public Payment? Payment { get; set; }
    public ICollection<Review> Reviews { get; set; } = new List<Review>();
    public Order? Order { get; set; }
    public ICollection<AddOn> AddOns { get; set; } = new List<AddOn>();
}
