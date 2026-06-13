using GreenCarWash.Models.DTOs.Request;
using GreenCarWash.Models.DTOs.Response;
using GreenCarWash.Services.Interfaces;
using GreenCarWash.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace GreenCarWash.Controllers;

[ApiController]
[Route("api/v1/payments")]
public class PaymentController : ControllerBase
{
    private readonly IPaymentService _payment;
    public PaymentController(IPaymentService payment) => _payment = payment;

    [Authorize(Roles = "Customer")]
    [HttpPost("initiate")]
    public async Task<ActionResult<ApiResponse<MockPaymentResponseDto>>> Initiate(
        [FromBody] InitiatePaymentDto dto)
    {
        var result = await _payment.InitiateAsync(dto.BookingId);
        return Ok(ApiResponse<MockPaymentResponseDto>.Ok(result));
    }

    [Authorize(Roles = "Customer")]
    [HttpPost("process")]
    public async Task<ActionResult<ApiResponse<MockPaymentResponseDto>>> Process(
        [FromBody] MockPaymentRequestDto dto)
    {
        var result = await _payment.ProcessAsync(dto);
        return Ok(ApiResponse<MockPaymentResponseDto>.Ok(result));
    }

    [Authorize(Roles = "Admin,Washer")]
    [HttpPost("create-link")]
    public async Task<ActionResult<ApiResponse<RazorpayPaymentLinkResponseDto>>> CreatePaymentLink(
        [FromBody] CreatePaymentLinkDto dto)
    {
        var result = await _payment.CreatePaymentLinkAsync(dto.BookingId);
        return Ok(ApiResponse<RazorpayPaymentLinkResponseDto>.Ok(result));
    }

    [Authorize(Roles = "Admin")]
    [HttpPost("verify/{bookingId}")]
    public async Task<ActionResult<ApiResponse<string>>> VerifyPayment(int bookingId)
    {
        await _payment.VerifyPaymentAsync(bookingId);
        return Ok(ApiResponse<string>.Ok("Payment verification completed."));
    }

    [Authorize]
    [HttpGet("{paymentId}/receipt")]
    public async Task<ActionResult<ApiResponse<ReceiptResponseDto>>> GetReceipt(int paymentId)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
        var receipt = await _payment.GetReceiptAsync(userId, paymentId);
        return Ok(ApiResponse<ReceiptResponseDto>.Ok(receipt));
    }

    [Authorize(Roles = "Admin")]
    [HttpPost("{paymentId}/refund")]
    public async Task<ActionResult<ApiResponse<MockPaymentResponseDto>>> Refund(
        int paymentId, [FromBody] RefundDto dto)
    {
        var result = await _payment.RefundAsync(paymentId, dto.Reason);
        return Ok(ApiResponse<MockPaymentResponseDto>.Ok(result));
    }
}

public record InitiatePaymentDto(int BookingId);
public record RefundDto(string? Reason);
