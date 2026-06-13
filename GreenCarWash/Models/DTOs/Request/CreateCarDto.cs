using System.ComponentModel.DataAnnotations;

namespace GreenCarWash.Models.DTOs.Request;

public class CreateCarDto
{
    [Required, MaxLength(100)] public string Make { get; set; } = string.Empty;
    [Required, MaxLength(100)] public string Model { get; set; } = string.Empty;
    [Required, Range(1900, 2100)] public int Year { get; set; }
    [Required, MaxLength(20)] public string LicensePlate { get; set; } = string.Empty;
    public string? CarImageUrl { get; set; }
}
