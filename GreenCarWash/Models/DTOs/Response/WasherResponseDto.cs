namespace GreenCarWash.Models.DTOs.Response;

public class WasherResponseDto
{
    public string WasherId { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string? PhoneNumber { get; set; }
    public string? ProfileImageUrl { get; set; }
    public decimal? AverageRating { get; set; }
    public decimal? TotalWaterSavedLtr { get; set; }
    public bool IsActive { get; set; }
    public DateTime CreatedAt { get; set; }
}
