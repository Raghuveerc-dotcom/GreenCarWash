using GreenCarWash.Models.DTOs.Request;
using GreenCarWash.Models.DTOs.Response;
using GreenCarWash.Services.Interfaces;
using GreenCarWash.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace GreenCarWash.Controllers;

[ApiController]
[Route("api/v1/bookings")]
public class BookingController : ControllerBase
{
    private readonly IBookingService _bookingService;
    private readonly IServicePlanService _planService;
    private readonly IAddOnService _addOnService;

    public BookingController(IBookingService bookingService,
        IServicePlanService planService, IAddOnService addOnService)
    {
        _bookingService = bookingService;
        _planService = planService;
        _addOnService = addOnService;
    }

    [Authorize(Roles = "Customer")]
    [HttpPost]
    public async Task<ActionResult<ApiResponse<BookingResponseDto>>> Create(
        [FromBody] BookingRequestDto dto)
    {
        if (!ModelState.IsValid)
            return BadRequest(ApiResponse<BookingResponseDto>.Fail("Validation failed"));

        var customerId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
        var result = await _bookingService.CreateBookingAsync(dto, customerId);
        return StatusCode(201, ApiResponse<BookingResponseDto>.Created(result));
    }

    [Authorize]
    [HttpGet("{id}")]
    public async Task<ActionResult<ApiResponse<BookingResponseDto>>> GetById(int id)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
        var result = await _bookingService.GetByIdAsync(id, userId);
        return Ok(ApiResponse<BookingResponseDto>.Ok(result));
    }

    [Authorize(Roles = "Customer")]
    [HttpPost("{id}/cancel")]
    public async Task<ActionResult<ApiResponse<string>>> Cancel(int id)
    {
        var customerId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
        await _bookingService.CancelBookingAsync(id, customerId);
        return Ok(ApiResponse<string>.Ok("Booking cancelled"));
    }

    [AllowAnonymous]
    [HttpGet("service-plans")]
    public async Task<ActionResult<ApiResponse<IList<object>>>> GetServicePlans()
    {
        var plans = await _planService.GetAllActiveAsync();
        return Ok(ApiResponse<IList<object>>.Ok(plans.Cast<object>().ToList()));
    }

    [AllowAnonymous]
    [HttpGet("addons")]
    public async Task<ActionResult<ApiResponse<IList<object>>>> GetAddOns()
    {
        var addons = await _addOnService.GetAllActiveAsync();
        return Ok(ApiResponse<IList<object>>.Ok(addons.Cast<object>().ToList()));
    }

    [HttpPost("validate-promo")]
    [Authorize(Roles = "Customer")]
    public async Task<IActionResult> ValidatePromo([FromBody] ValidatePromoDto dto)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
        var result = await _bookingService.ValidatePromoCodeAsync(userId, dto);
        return Ok(ApiResponse<object>.Ok(result));
    }
}
