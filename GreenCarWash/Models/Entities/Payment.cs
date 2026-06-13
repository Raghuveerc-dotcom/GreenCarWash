using GreenCarWash.Models.Enums;

namespace GreenCarWash.Models.Entities;

public class Payment
{
    public int PaymentId { get; set; }
    public int BookingId { get; set; }

    public string? MockTransactionId { get; set; }
    public string? RazorpayOrderId { get; set; }
    public string? RazorpayPaymentId { get; set; }
    public string? PaymentLinkUrl { get; set; }

    public decimal Amount { get; set; }
    public PaymentStatus Status { get; set; } = PaymentStatus.Pending;

    public string SimulatedGateway { get; set; } = "MockGateway v1.0";

    public DateTime? ProcessedAt { get; set; }
    public string? AfterWashPhotoUrl { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public Booking Booking { get; set; } = null!;
}
