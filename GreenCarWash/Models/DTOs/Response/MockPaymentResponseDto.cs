namespace GreenCarWash.Models.DTOs.Response;

public class MockPaymentResponseDto
{
    public int    PaymentId     { get; set; }
    public string TransactionId { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public string Gateway { get; set; } = "MockGateway v1.0";
    public decimal AmountCharged { get; set; }
    public string Message { get; set; } = string.Empty;
    public DateTime ProcessedAt { get; set; }
}
