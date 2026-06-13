using GreenCarWash.Models.DTOs.Request;
using GreenCarWash.Models.DTOs.Response;
using GreenCarWash.Exceptions;
using GreenCarWash.Services.Interfaces;
using GreenCarWash.Models.Entities;
using GreenCarWash.Models.Enums;
using GreenCarWash.Repositories.Interfaces;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Razorpay.Api;

namespace GreenCarWash.Services;

public class RazorpayPaymentService : IPaymentService
{
    private readonly RazorpaySettings _settings;
    private readonly IPaymentRepository _paymentRepo;
    private readonly IBookingRepository _bookingRepo;
    private readonly IEmailService _email;
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly ILogger<RazorpayPaymentService> _logger;

    public RazorpayPaymentService(
        IOptions<RazorpaySettings> settings,
        IPaymentRepository paymentRepo,
        IBookingRepository bookingRepo,
        IEmailService email,
        UserManager<ApplicationUser> userManager,
        ILogger<RazorpayPaymentService> logger)
    {
        _settings = settings.Value;
        _paymentRepo = paymentRepo;
        _bookingRepo = bookingRepo;
        _email = email;
        _userManager = userManager;
        _logger = logger;
    }

    public async Task<RazorpayPaymentLinkResponseDto> CreatePaymentLinkAsync(int bookingId)
    {
        var booking = await _bookingRepo.GetByIdAsync(bookingId)
            ?? throw new NotFoundException("Booking", bookingId);

        if (booking.Status != BookingStatus.Accepted)
            throw new BusinessRuleException(
                $"Payment link can only be created for Accepted bookings. Current status: {booking.Status}");

        var existingPayment = await _paymentRepo.GetByBookingIdAsync(bookingId);
        if (existingPayment != null && existingPayment.Status == PaymentStatus.Success)
            throw new BusinessRuleException("This booking is already paid.");

        GreenCarWash.Models.Entities.Payment payment;
        if (existingPayment == null)
        {
            payment = new GreenCarWash.Models.Entities.Payment
            {
                BookingId = bookingId,
                Amount = booking.FinalAmount,
                Status = PaymentStatus.Pending,
                SimulatedGateway = "Razorpay"
            };
            payment = await _paymentRepo.AddAsync(payment);
        }
        else
        {
            payment = existingPayment;
            if (!string.IsNullOrEmpty(payment.PaymentLinkUrl))
            {
                return new RazorpayPaymentLinkResponseDto
                {
                    PaymentLinkUrl = payment.PaymentLinkUrl,
                    RazorpayOrderId = payment.RazorpayOrderId ?? "",
                    Amount = booking.FinalAmount,
                    Status = "Pending",
                    Message = "Payment link already exists. A new email has been sent."
                };
            }
        }

        try
        {
            var client = new RazorpayClient(_settings.KeyId, _settings.KeySecret);

            var amountPaise = (int)(booking.FinalAmount * 100);
            var options = new Dictionary<string, object>
            {
                { "amount", amountPaise },
                { "currency", "INR" },
                { "accept_partial", false },
                { "expire_by", DateTimeOffset.UtcNow.AddHours(48).ToUnixTimeSeconds() },
                { "reference_id", $"GCW-BK{bookingId}" },
                { "description", $"GreenCarWash Booking #{bookingId}" },
                {
                    "customer", new Dictionary<string, object>
                    {
                        { "name", $"{booking.Customer?.FirstName ?? ""} {booking.Customer?.LastName ?? ""}" },
                        { "email", booking.Customer?.Email ?? "" },
                        { "contact", booking.Customer?.PhoneNumber ?? "" }
                    }
                },
                {
                    "notify", new Dictionary<string, object>
                    {
                        { "email", true },
                        { "sms", false }
                    }
                },
                { "callback_url", "https://rzp.io/" },
                { "callback_method", "get" },
                {
                    "notes", new Dictionary<string, object>
                    {
                        { "booking_id", bookingId.ToString() },
                        { "policy", "Payment for GreenCarWash car wash service" }
                    }
                }
            };

            var link = client.PaymentLink.Create(options);

            payment.RazorpayOrderId = link["id"]?.ToString() ?? string.Empty;
            payment.PaymentLinkUrl = link["short_url"]?.ToString() ?? string.Empty;
            payment.SimulatedGateway = "Razorpay";
            await _paymentRepo.UpdateAsync(payment);

            var customer = await _userManager.FindByIdAsync(booking.CustomerId);
            if (customer != null)
            {
                await _email.SendPaymentLinkAsync(customer, bookingId, payment.PaymentLinkUrl, booking.FinalAmount);
            }

            _logger.LogInformation(
                "Razorpay payment link created for Booking {BookingId}: {LinkUrl}",
                bookingId, payment.PaymentLinkUrl);

            return new RazorpayPaymentLinkResponseDto
            {
                PaymentLinkUrl = payment.PaymentLinkUrl,
                RazorpayOrderId = payment.RazorpayOrderId,
                Amount = booking.FinalAmount,
                Status = "Pending",
                Message = "Payment link sent to customer email."
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to create Razorpay payment link for Booking {BookingId}", bookingId);
            throw new PaymentException("Failed to create Razorpay payment link. Please try again or switch to mock payment.", ex);
        }
    }

    public async Task VerifyPaymentAsync(int bookingId)
    {
        var payment = await _paymentRepo.GetByBookingIdAsync(bookingId);
        if (payment == null)
            throw new NotFoundException("Payment for booking", bookingId);

        if (payment.Status == PaymentStatus.Success)
            return;

        if (string.IsNullOrEmpty(payment.RazorpayOrderId))
            throw new BusinessRuleException("No Razorpay payment link found for this booking.");

        try
        {
            var client = new RazorpayClient(_settings.KeyId, _settings.KeySecret);
            var link = client.PaymentLink.Fetch(payment.RazorpayOrderId);
            var razorpayStatus = (string)link["status"];

            switch (razorpayStatus)
            {
                case "paid":
                    payment.Status = PaymentStatus.Success;
                    payment.RazorpayPaymentId = link["payment_id"]?.ToString() ?? link["paid_at"]?.ToString();
                    payment.ProcessedAt = DateTime.UtcNow;
                    await _paymentRepo.UpdateAsync(payment);

                    var booking = await _bookingRepo.GetByIdAsync(bookingId);
                    if (booking != null)
                    {
                        booking.Status = BookingStatus.Completed;
                        booking.UpdatedAt = DateTime.UtcNow;
                        await _bookingRepo.UpdateAsync(booking);

                        var customer = await _userManager.FindByIdAsync(booking.CustomerId);
                        if (customer != null)
                            await _email.SendReceiptAsync(payment, customer);
                    }

                    _logger.LogInformation(
                        "Razorpay payment verified for Booking {BookingId}. Payment successful.",
                        bookingId);
                    break;

                case "cancelled":
                case "expired":
                    payment.Status = PaymentStatus.Failed;
                    await _paymentRepo.UpdateAsync(payment);
                    _logger.LogWarning(
                        "Razorpay payment link for Booking {BookingId} is {Status}.",
                        bookingId, razorpayStatus);
                    break;

                default:
                    _logger.LogInformation(
                        "Razorpay payment for Booking {BookingId} is still {Status}.",
                        bookingId, razorpayStatus);
                    break;
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to verify Razorpay payment for Booking {BookingId}", bookingId);
            throw new PaymentException("Failed to verify Razorpay payment status.", ex);
        }
    }

    public async Task<MockPaymentResponseDto> InitiateAsync(int bookingId)
    {
        var link = await CreatePaymentLinkAsync(bookingId);
        return new MockPaymentResponseDto
        {
            PaymentId = 0,
            TransactionId = link.RazorpayOrderId,
            Status = "Pending",
            Gateway = "Razorpay",
            AmountCharged = link.Amount,
            Message = link.Message,
            ProcessedAt = DateTime.UtcNow
        };
    }

    public async Task<MockPaymentResponseDto> ProcessAsync(MockPaymentRequestDto dto)
    {
        await VerifyPaymentAsync(dto.BookingId);
        var payment = await _paymentRepo.GetByBookingIdAsync(dto.BookingId);
        return new MockPaymentResponseDto
        {
            PaymentId = payment?.PaymentId ?? 0,
            TransactionId = payment?.RazorpayOrderId ?? "",
            Status = payment?.Status.ToString() ?? "Pending",
            Gateway = "Razorpay",
            AmountCharged = dto.Amount,
            Message = payment?.Status == PaymentStatus.Success
                ? "Payment processed successfully via Razorpay."
                : "Payment verification completed. Check status.",
            ProcessedAt = DateTime.UtcNow
        };
    }

    public async Task<MockPaymentResponseDto> RefundAsync(int paymentId, string? reason)
    {
        var payment = await _paymentRepo.GetByIdAsync(paymentId)
            ?? throw new NotFoundException("Payment", paymentId);

        if (payment.Status != PaymentStatus.Success)
            throw new BusinessRuleException("Only successful payments can be refunded.");

        if (!string.IsNullOrEmpty(payment.RazorpayPaymentId))
        {
            try
            {
                var client = new RazorpayClient(_settings.KeyId, _settings.KeySecret);
                var refundParams = new Dictionary<string, object>
                {
                    { "payment_id", payment.RazorpayPaymentId },
                    { "amount", (int)(payment.Amount * 100) },
                    { "notes", new Dictionary<string, object>
                        {
                            { "booking_id", payment.BookingId.ToString() },
                            { "reason", reason ?? "Not specified" }
                        }
                    }
                };
                client.Payment.Refund(refundParams);
                _logger.LogInformation(
                    "Razorpay refund initiated for Payment {PaymentId}, Booking {BookingId}",
                    paymentId, payment.BookingId);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Razorpay refund failed for Payment {PaymentId}", paymentId);
                throw new PaymentException("Failed to process refund through Razorpay.", ex);
            }
        }

        payment.Status = PaymentStatus.Refunded;
        await _paymentRepo.UpdateAsync(payment);

        return new MockPaymentResponseDto
        {
            TransactionId = "REFUND-" + (payment.RazorpayOrderId ?? payment.MockTransactionId),
            Status = PaymentStatus.Refunded.ToString(),
            Gateway = "Razorpay",
            AmountCharged = payment.Amount,
            Message = $"Refund issued. Reason: {reason ?? "Not specified"}.",
            ProcessedAt = DateTime.UtcNow
        };
    }

    public Task<string> GetClientTokenAsync(string customerId)
    {
        return Task.FromResult(_settings.KeyId);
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
            TransactionId = payment.RazorpayPaymentId ?? payment.MockTransactionId ?? "",
            PaidAt = payment.ProcessedAt ?? payment.CreatedAt,
            ServiceAddress = booking.ServiceAddress
        };
    }
}
