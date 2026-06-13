namespace GreenCarWash.Models.DTOs.Response;

public class PromoCodeResponseDto
{
    public int PromoCodeId { get; set; }
    public string Code { get; set; } = string.Empty;
    public string DiscountType { get; set; } = string.Empty;
    public decimal DiscountValue { get; set; }
    public DateTime? ExpiryDate { get; set; }
    public int? MaxUsageCount { get; set; }
    public int UsedCount { get; set; }
    public bool IsActive { get; set; }
}
