using GreenCarWash.Models.DTOs.Request;
using GreenCarWash.Models.DTOs.Response;

namespace GreenCarWash.Services.Interfaces;

public interface IPaymentService
{
    Task<MockPaymentResponseDto> InitiateAsync(int bookingId);
    Task<MockPaymentResponseDto> ProcessAsync(MockPaymentRequestDto dto);
    Task<MockPaymentResponseDto> RefundAsync(int paymentId, string? reason);
    Task<string> GetClientTokenAsync(string customerId);
    Task<ReceiptResponseDto> GetReceiptAsync(string customerId, int paymentId);
    Task<RazorpayPaymentLinkResponseDto> CreatePaymentLinkAsync(int bookingId);
    Task VerifyPaymentAsync(int bookingId);
}
