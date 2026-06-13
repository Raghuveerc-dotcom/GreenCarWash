using System.ComponentModel.DataAnnotations;

namespace GreenCarWash.Models.Entities;

public class Car
{
    public int CarId { get; set; }  // EF Core auto-increments this (IDENTITY column)

    [Required]
    public string CustomerId { get; set; } = string.Empty;  // FK → ApplicationUser.Id

    [Required, MaxLength(100)]
    public string Make { get; set; } = string.Empty;   // e.g. Toyota

    [Required, MaxLength(100)]
    public string Model { get; set; } = string.Empty;  // e.g. Camry

    public int? Year { get; set; }

    [Required, MaxLength(20)]
    public string? LicensePlate { get; set; } = string.Empty;  // UNIQUE index in DB

    [MaxLength(500)]
    public string? CarImageUrl { get; set; }

    // Soft-delete instead of hard delete — preserves booking history
    public bool IsActive { get; set; } = true;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    // Navigation
    public ApplicationUser Customer { get; set; } = null!;
    public ICollection<Booking> Bookings { get; set; } = new List<Booking>();
}
