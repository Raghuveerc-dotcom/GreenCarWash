namespace GreenCarWash.Models.DTOs.Response;

public class ReceiptResponseDto
{
    public int PaymentId { get; set; }
    public int BookingId { get; set; }
    public string CustomerName { get; set; } = string.Empty;
    public string ServicePlanName { get; set; } = string.Empty;
    public List<string> AddOnNames { get; set; } = new();
    public string WasherName { get; set; } = string.Empty;
    public decimal TotalAmount { get; set; }
    public decimal DiscountAmount { get; set; }
    public decimal FinalAmount { get; set; }
    public string Status { get; set; } = string.Empty;
    public string TransactionId { get; set; } = string.Empty;
    public DateTime? PaidAt { get; set; }
    public string ServiceAddress { get; set; } = string.Empty;
}
