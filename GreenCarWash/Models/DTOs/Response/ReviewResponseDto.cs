namespace GreenCarWash.Models.DTOs.Response;

public class ReviewResponseDto
{
    public int ReviewId { get; set; }
    public int BookingId { get; set; }
    public string ReviewerId { get; set; } = string.Empty;
    public string ReviewerName { get; set; } = string.Empty;
    public string RevieweeId { get; set; } = string.Empty;
    public string ReviewerRole { get; set; } = string.Empty;
    public int Rating { get; set; }
    public string? Comments { get; set; }
    public DateTime CreatedAt { get; set; }
}
