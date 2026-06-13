using System.ComponentModel.DataAnnotations;
using GreenCarWash.Models.Enums;

namespace GreenCarWash.Models.Entities;

public class Order
{
    public int OrderId { get; set; }
    public int BookingId { get; set; }  // 1:1 with Booking

    [Required, MaxLength(20)]
    public BookingStatus Status { get; set; } = BookingStatus.Pending;
    // Which admin assigned this order (nullable — set on manual assignment)
    public string? AssignedById { get; set; }

    public DateTime? StartedAt { get; set; }
    public DateTime? CompletedAt { get; set; }

    [MaxLength(1000)]
    public string? AdminNotes { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public Booking Booking { get; set; } = null!;
}
