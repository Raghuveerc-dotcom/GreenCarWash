namespace GreenCarWash.Models.DTOs.Response;

public class RazorpayPaymentLinkResponseDto
{
    public string PaymentLinkUrl { get; set; } = string.Empty;
    public string RazorpayOrderId { get; set; } = string.Empty;
    public decimal Amount { get; set; }
    public string Status { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;
}
