namespace GreenCarWash.Models.DTOs.Response;

public class PromoValidationResponseDto
{
    public bool IsValid { get; set; }
    public decimal DiscountAmount { get; set; }
    public string Message { get; set; } = string.Empty;
}
