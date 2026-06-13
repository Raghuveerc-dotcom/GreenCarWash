using System.ComponentModel.DataAnnotations;
using GreenCarWash.Models.Enums;

namespace GreenCarWash.Models.Entities;

public class PromoCode
{
    public int PromoCodeId { get; set; }

    [Required, MaxLength(50)]
    public string Code { get; set; } = string.Empty;  // UNIQUE INDEX — e.g. SAVE10

    public DiscountType DiscountType { get; set; }   // Percentage or Fixed
    public decimal DiscountValue { get; set; }        // e.g. 10 (10% off) or 5.00 ($5 off)
    public DateTime? ExpiryDate { get; set; }
    public int MaxUsageCount { get; set; }            // 0 = unlimited
    public int UsedCount { get; set; } = 0;           // incremented on each valid use
    public bool IsActive { get; set; } = true;

    public ICollection<Booking> Bookings { get; set; } = new List<Booking>();
}
