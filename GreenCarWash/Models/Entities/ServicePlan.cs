using System.ComponentModel.DataAnnotations;

namespace GreenCarWash.Models.Entities;

public class ServicePlan
{
    public int ServicePlanId { get; set; }

    [Required, MaxLength(150)]
    public string Name { get; set; } = string.Empty;  // e.g. Basic Wash, Premium Detail

    [MaxLength(500)]
    public string? Description { get; set; }

    public decimal Price { get; set; }           // DECIMAL(10,2) in DB
    public int DurationMinutes { get; set; }      // estimated wash time
    public bool IsActive { get; set; } = true;

    public ICollection<Booking> Bookings { get; set; } = new List<Booking>();
}
