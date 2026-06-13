namespace GreenCarWash.Exceptions;

/// <summary>
/// Thrown when payment processing fails at the gateway level.
/// Maps to HTTP 402 Payment Required.
/// </summary>
public class PaymentException : Exception
{
    public string? GatewayCode { get; }

    public PaymentException(string message)
        : base(message) { }

    public PaymentException(string message, string gatewayCode)
        : base(message)
    {
        GatewayCode = gatewayCode;
    }

    public PaymentException(string message, Exception innerException)
        : base(message, innerException) { }
}
