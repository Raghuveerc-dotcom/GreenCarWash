namespace GreenCarWash.Models.DTOs.Response;

public class CarResponseDto
{
    public int CarId { get; set; }
    public string Make { get; set; } = string.Empty;
    public string Model { get; set; } = string.Empty;
    public int? Year { get; set; }
    public string? LicensePlate { get; set; }
    public string? CarImageUrl { get; set; }
    public bool IsActive { get; set; }
}
