using System.ComponentModel.DataAnnotations;

namespace GreenCarWash.Models.DTOs.Request;

public class BookingRequestDto
{
    [Required]
    public int CarId { get; set; }

    [Required]
    public int ServicePlanId { get; set; }

    public List<int> AddOnIds { get; set; } = new();

    [Required, MaxLength(500)]
    public string ServiceAddress { get; set; } = string.Empty;

    public decimal? Latitude { get; set; }
    public decimal? Longitude { get; set; }

    // null = Wash Now; provide a future DateTime = Schedule Later
    public DateTime? ScheduledAt { get; set; }

    public string? PromoCode { get; set; }

    [MaxLength(1000)]
    public string? CustomerNotes { get; set; }
}
