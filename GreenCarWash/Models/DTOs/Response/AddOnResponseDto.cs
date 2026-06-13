namespace GreenCarWash.Models.DTOs.Response;

public class AddOnResponseDto
{
    public int AddOnId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public decimal Price { get; set; }
    public bool IsActive { get; set; }
}
