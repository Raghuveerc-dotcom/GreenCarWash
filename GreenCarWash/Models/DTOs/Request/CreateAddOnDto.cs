using System.ComponentModel.DataAnnotations;

namespace GreenCarWash.Models.DTOs.Request;

public class CreateAddOnDto
{
    [Required] public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    [Required, Range(0.01, 999)] public decimal Price { get; set; }
}

public class UpdateAddOnDto : CreateAddOnDto
{
    public bool IsActive { get; set; } = true;
}
