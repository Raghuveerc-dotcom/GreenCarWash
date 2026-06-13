using GreenCarWash.Models.DTOs.Request;
using GreenCarWash.Models.DTOs.Response;
using GreenCarWash.Exceptions;
using GreenCarWash.Services.Interfaces;
using GreenCarWash.Models.Entities;
using GreenCarWash.Models.Enums;
using GreenCarWash.Repositories.Interfaces;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Logging;

namespace GreenCarWash.Services;

public class MockPaymentService : IPaymentService
{
    private readonly IPaymentRepository _paymentRepo;
    private readonly IBookingRepository _bookingRepo;
    private readonly IEmailService _email;
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly ILogger<MockPaymentService> _logger;

    public MockPaymentService(IPaymentRepository paymentRepo, IBookingRepository bookingRepo,
        IEmailService email, UserManager<ApplicationUser> userManager,
        ILogger<MockPaymentService> logger)
    {
        _paymentRepo = paymentRepo; _bookingRepo = bookingRepo;
        _email = email; _userManager = userManager; _logger = logger;
    }

    public async Task<MockPaymentResponseDto> InitiateAsync(int bookingId)
    {
        var booking = await _bookingRepo.GetByIdAsync(bookingId)
            ?? throw new NotFoundException("Booking", bookingId);

        var payment = new Payment
        {
            BookingId = bookingId,
            Amount = booking.FinalAmount,
            Status = PaymentStatus.Pending
        };
        var saved = await _paymentRepo.AddAsync(payment);

        return new MockPaymentResponseDto
        {
            TransactionId = $"INIT-{saved.PaymentId}",
            Status = PaymentStatus.Pending.ToString(),
            Gateway = "MockGateway v1.0",
            AmountCharged = saved.Amount,
            Message = "Payment initiated. Call /process to complete.",
            ProcessedAt = DateTime.UtcNow
        };
    }

    public async Task<MockPaymentResponseDto> ProcessAsync(MockPaymentRequestDto dto)
    {
        var payment = await _paymentRepo.GetByBookingIdAsync(dto.BookingId)
            ?? throw new NotFoundException(
                $"Payment for booking {dto.BookingId} not found. Call /initiate first.");

        // Move to Processing state
        payment.Status = PaymentStatus.Processing;
        await _paymentRepo.UpdateAsync(payment);

        // Simulate gateway latency — a real gateway takes ~300-800ms
        await Task.Delay(300);

        if (dto.SimulateFailure)
        {
            payment.Status = PaymentStatus.Failed;
            await _paymentRepo.UpdateAsync(payment);
            _logger.LogWarning("MockPayment FAILED for Booking {Id}", dto.BookingId);

            var cust = await _userManager.FindByIdAsync(
                (await _bookingRepo.GetByIdAsync(dto.BookingId))!.CustomerId);
            if (cust != null)
                await _email.SendPaymentFailedAsync(cust, dto.BookingId);

            return Fail(payment);
        }

        // SUCCESS
        payment.MockTransactionId = Guid.NewGuid().ToString("N").ToUpper();
        payment.Status = PaymentStatus.Success;
        payment.ProcessedAt = DateTime.UtcNow;
        payment.Amount = dto.Amount;
        await _paymentRepo.UpdateAsync(payment);

        // Update booking to Completed
        var booking = await _bookingRepo.GetByIdAsync(dto.BookingId);
        if (booking != null)
        {
            booking.Status = BookingStatus.Completed;
            await _bookingRepo.UpdateAsync(booking);

            var customer = await _userManager.FindByIdAsync(booking.CustomerId);
            if (customer != null)
                await _email.SendReceiptAsync(payment, customer);
        }

        _logger.LogInformation("MockPayment SUCCESS TxId:{Id}", payment.MockTransactionId);

        return new MockPaymentResponseDto
        {
            PaymentId     = payment.PaymentId,
            TransactionId = payment.MockTransactionId!,
            Status = PaymentStatus.Success.ToString(),
            Gateway = "MockGateway v1.0",
            AmountCharged = dto.Amount,
            Message = $"Payment of ${dto.Amount:F2} processed successfully via MockGateway.",
            ProcessedAt = payment.ProcessedAt!.Value
        };
    }

    public async Task<MockPaymentResponseDto> RefundAsync(int paymentId, string? reason)
    {
        var payment = await _paymentRepo.GetByIdAsync(paymentId)
            ?? throw new NotFoundException("Payment", paymentId);

        if (payment.Status != PaymentStatus.Success)
            throw new BusinessRuleException("Only successful payments can be refunded.");

        payment.Status = PaymentStatus.Refunded;
        await _paymentRepo.UpdateAsync(payment);

        return new MockPaymentResponseDto
        {
            TransactionId = "REFUND-" + payment.MockTransactionId,
            Status = PaymentStatus.Refunded.ToString(),
            Gateway = "MockGateway v1.0",
            AmountCharged = payment.Amount,
            Message = $"Refund issued. Reason: {reason ?? "Not specified"}.",
            ProcessedAt = DateTime.UtcNow
        };
    }


    public Task<string> GetClientTokenAsync(string customerId)
    {
        // In production: return Braintree gateway.ClientToken.GenerateAsync()
        // For mock: return a simulated token string
        var mockToken = Convert.ToBase64String(
            System.Text.Encoding.UTF8.GetBytes($"mock-client-token-{customerId}-{Guid.NewGuid()}"));
        return Task.FromResult(mockToken);
    }

    public async Task<ReceiptResponseDto> GetReceiptAsync(string customerId, int paymentId)
    {
        var payment = await _paymentRepo.GetByIdAsync(paymentId)
            ?? throw new NotFoundException($"Payment {paymentId} not found.");

        var booking = payment.Booking
            ?? throw new NotFoundException("Booking for this payment not found.");

        if (booking.CustomerId != customerId)
            throw new UnauthorizedException("You cannot access this receipt.");

        return new ReceiptResponseDto
        {
            PaymentId = payment.PaymentId,
            BookingId = booking.BookingId,
            CustomerName = booking.Customer != null
                ? $"{booking.Customer.FirstName} {booking.Customer.LastName}" : "",
            ServicePlanName = booking.ServicePlan?.Name ?? "",
            AddOnNames = booking.AddOns?.Select(a => a.Name).ToList() ?? new(),
            WasherName = booking.Washer != null
                ? $"{booking.Washer.FirstName} {booking.Washer.LastName}" : "Unassigned",
            TotalAmount = booking.TotalAmount,
            DiscountAmount = booking.DiscountAmount,
            FinalAmount = booking.FinalAmount,
            Status = payment.Status.ToString(),
            TransactionId = payment.MockTransactionId ?? "",
            PaidAt = payment.CreatedAt,
            ServiceAddress = booking.ServiceAddress
        };
    }


    public Task<RazorpayPaymentLinkResponseDto> CreatePaymentLinkAsync(int bookingId)
    {
        throw new BusinessRuleException("Mock payment provider does not support Razorpay payment links. Set PaymentGateway:Provider to 'Razorpay' in appsettings.");
    }

    public Task VerifyPaymentAsync(int bookingId)
    {
        throw new BusinessRuleException("Mock payment provider does not support Razorpay verification. Set PaymentGateway:Provider to 'Razorpay' in appsettings.");
    }

    private static MockPaymentResponseDto Fail(Payment p) => new()
    {
        TransactionId = "FAILED-" + Guid.NewGuid().ToString("N")[..8].ToUpper(),
        Status = PaymentStatus.Failed.ToString(),
        Gateway = "MockGateway v1.0",
        AmountCharged = p.Amount,
        Message = "Payment simulation failed. In production this would decline the card.",
        ProcessedAt = DateTime.UtcNow
    };
}
