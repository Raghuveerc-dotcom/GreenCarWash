using System.ComponentModel.DataAnnotations;

namespace GreenCarWash.Models.DTOs.Request;

public class CreatePromoCodeDto
{
    [Required] public string Code { get; set; } = string.Empty;
    [Required] public string DiscountType { get; set; } = "Fixed"; // Fixed or Percentage
    [Required, Range(0.01, 9999)] public decimal DiscountValue { get; set; }
    public DateTime? ExpiryDate { get; set; }
    public int? MaxUsageCount { get; set; }
}

public class UpdatePromoCodeDto : CreatePromoCodeDto
{
    public bool IsActive { get; set; } = true;
}
