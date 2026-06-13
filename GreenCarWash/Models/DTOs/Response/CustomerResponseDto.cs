namespace GreenCarWash.Models.DTOs.Response;

public class CustomerResponseDto
{
    public string CustomerId { get; set; } = string.Empty;  // string GUID from Identity
    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string? PhoneNumber { get; set; }
    public string? ProfileImageUrl { get; set; }
    public bool IsActive { get; set; }
    public DateTime CreatedAt { get; set; }
}
