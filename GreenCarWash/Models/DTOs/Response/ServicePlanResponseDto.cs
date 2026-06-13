namespace GreenCarWash.Models.DTOs.Response;

public class ServicePlanResponseDto
{
    public int ServicePlanId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public decimal Price { get; set; }
    public int DurationMinutes { get; set; }
    public bool IsActive { get; set; }
}
