using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;

namespace GreenCarWash.Models.Entities;

// IdentityUser provides: Id, Email, PasswordHash, PhoneNumber,
//   SecurityStamp, LockoutEnabled, AccessFailedCount, etc.
public class ApplicationUser : IdentityUser
{
    [Required, MaxLength(100)]
    public string FirstName { get; set; } = string.Empty;

    [Required, MaxLength(100)]
    public string LastName { get; set; } = string.Empty;

    [MaxLength(500)]
    public string? ProfileImageUrl { get; set; }

    // Soft-delete: deactivated users cannot login but data is preserved
    public bool IsActive { get; set; } = true;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    // ── Washer-only fields (null for Customer and Admin) ──────────────
    public decimal? AverageRating { get; set; }       // recalculated after each review
    public decimal? TotalWaterSavedLtr { get; set; }  // drives leaderboard ranking

    // ── EF Core navigation properties (loaded via .Include()) ─────────
    public ICollection<Car> Cars { get; set; } = new List<Car>();
    public ICollection<Booking> CustomerBookings { get; set; } = new List<Booking>();
    public ICollection<Booking> WasherBookings { get; set; } = new List<Booking>();
    public ICollection<Notification> Notifications { get; set; } = new List<Notification>();
}
