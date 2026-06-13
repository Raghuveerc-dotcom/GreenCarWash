using GreenCarWash.Models.DTOs.Response;
using GreenCarWash.Models.DTOs.Request;
using GreenCarWash.Services.Interfaces;
using GreenCarWash.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace GreenCarWash.Controllers;

[ApiController]
[Route("api/v1/washers")]
[Authorize(Roles = "Washer")]
public class WasherController : ControllerBase
{
    private readonly IWasherService _washerService;
    public WasherController(IWasherService ws) => _washerService = ws;

    private string WasherId => User.FindFirstValue(ClaimTypes.NameIdentifier)!;

    [HttpGet("requests")]
    public async Task<ActionResult<ApiResponse<IList<BookingResponseDto>>>> GetRequests()
    {
        var result = await _washerService.GetPendingRequestsAsync();
        return Ok(ApiResponse<IList<BookingResponseDto>>.Ok(result));
    }

    [HttpPost("requests/{id}/accept")]
    public async Task<ActionResult<ApiResponse<string>>> Accept(int id)
    {
        await _washerService.AcceptRequestAsync(id, WasherId);
        return Ok(ApiResponse<string>.Ok(
            "Request accepted. Customer has been notified."));
    }

    [HttpPost("requests/{id}/decline")]
    public async Task<ActionResult<ApiResponse<string>>> Decline(int id)
    {
        await _washerService.DeclineRequestAsync(id, WasherId);
        return Ok(ApiResponse<string>.Ok("Request declined."));
    }

    [HttpPost("{id}/start")]
    public async Task<ActionResult<ApiResponse<string>>> Start(int id)
    {
        await _washerService.StartWashAsync(id, WasherId);
        return Ok(ApiResponse<string>.Ok(
            "Wash started. Customer has been notified."));
    }

    [HttpPost("{id}/complete")]
    public async Task<ActionResult<ApiResponse<string>>> Complete(
        int id, [FromBody] CompleteWashDto dto)
    {
        await _washerService.CompleteWashAsync(id, WasherId, dto.AfterWashPhotoUrl);
        return Ok(ApiResponse<string>.Ok("Wash completed."));
    }

    [HttpGet("profile")]
    public async Task<IActionResult> GetProfile()
    {
        var washerId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
        var profile = await _washerService.GetProfileAsync(washerId);
        return Ok(ApiResponse<object>.Ok(profile));
    }

    // PUT api/v1/washers/profile
    [HttpPut("profile")]
    public async Task<IActionResult> UpdateProfile([FromBody] UpdateProfileDto dto)
    {
        var washerId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
        var updated = await _washerService.UpdateProfileAsync(washerId, dto);
        return Ok(ApiResponse<object>.Ok(updated, "Profile updated."));
    }
}

public record CompleteWashDto(string? AfterWashPhotoUrl);
