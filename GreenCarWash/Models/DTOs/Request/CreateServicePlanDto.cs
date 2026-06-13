using System.ComponentModel.DataAnnotations;

namespace GreenCarWash.Models.DTOs.Request;

public class CreateServicePlanDto
{
    [Required] public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    [Required, Range(0.01, 9999)] public decimal Price { get; set; }
    public int DurationMinutes { get; set; } = 60;
}

public class UpdateServicePlanDto : CreateServicePlanDto
{
    public bool IsActive { get; set; } = true;
}
