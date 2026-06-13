namespace GreenCarWash.Models.Enums;

public enum PaymentStatus
{
    Pending,    // Payment record created but not yet processed
    Processing, // Payment in progress (300ms mock delay)
    Success,    // Payment completed successfully
    Failed,     // Payment failed (simulated via SimulateFailure flag)
    Refunded    // Admin issued a refund
}
