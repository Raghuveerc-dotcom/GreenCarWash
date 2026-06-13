using System.ComponentModel.DataAnnotations;

namespace GreenCarWash.Models.DTOs.Request;

public class ReviewRequestDto
{
    [Required]
    public int BookingId { get; set; }

    [Required, Range(1, 5)]
    public byte Rating { get; set; }

    [MaxLength(2000)]
    public string? Comments { get; set; }
    public string RevieweeId { get; set; } = string.Empty;
}
