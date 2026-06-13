using GreenCarWash.Models.DTOs.Request;
using GreenCarWash.Models.DTOs.Response;
using GreenCarWash.Services.Interfaces;
using GreenCarWash.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace GreenCarWash.Controllers;

[ApiController]
[Route("api/v1/auth")]
public class AuthController : ControllerBase
{
    private readonly IAuthService _auth;
    public AuthController(IAuthService auth) => _auth = auth;

    [HttpPost("register")]
    public async Task<ActionResult<ApiResponse<AuthResponseDto>>> Register(
        [FromBody] RegisterRequestDto dto)
    {
        if (!ModelState.IsValid)
            return BadRequest(ApiResponse<AuthResponseDto>.Fail(
                ModelState.Values
                    .SelectMany(v => v.Errors)
                    .Select(e => e.ErrorMessage),
                "Validation failed", 400));

        var result = await _auth.RegisterAsync(dto);
        return StatusCode(201, ApiResponse<AuthResponseDto>.Created(result,
            "Registration successful"));
    }

    [HttpPost("login")]
    public async Task<ActionResult<ApiResponse<AuthResponseDto>>> Login(
        [FromBody] LoginRequestDto dto)
    {
        var result = await _auth.LoginAsync(dto);
        return Ok(ApiResponse<AuthResponseDto>.Ok(result, "Login successful"));
    }

    [Authorize]
    [HttpPost("change-password")]
    public async Task<ActionResult<ApiResponse<string>>> ChangePassword(
        [FromBody] ChangePasswordDto dto)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
        await _auth.ChangePasswordAsync(userId, dto.CurrentPassword, dto.NewPassword);
        return Ok(ApiResponse<string>.Ok("Password changed successfully"));
    }

    [HttpPost("washer/register")]
    public async Task<ActionResult<ApiResponse<AuthResponseDto>>> RegisterWasher(
        [FromBody] WasherRegisterDto dto)
    {
        if (!ModelState.IsValid)
            return BadRequest(ApiResponse<AuthResponseDto>.Fail(
                ModelState.Values
                    .SelectMany(v => v.Errors)
                    .Select(e => e.ErrorMessage),
                "Validation failed", 400));

        var result = await _auth.RegisterWasherAsync(dto);
        return StatusCode(201, ApiResponse<AuthResponseDto>.Created(result,
            "Washer registration successful"));
    }

    [HttpPost("washer/login")]
    public async Task<IActionResult> WasherLogin([FromBody] LoginRequestDto dto)
    {
        var response = await _auth.WasherLoginAsync(dto);
        return Ok(ApiResponse<object>.Ok(response, "Washer login successful."));
    }

    // POST api/v1/auth/admin/login
    [HttpPost("admin/login")]
    public async Task<IActionResult> AdminLogin([FromBody] LoginRequestDto dto)
    {
        var response = await _auth.AdminLoginAsync(dto);
        return Ok(ApiResponse<object>.Ok(response, "Admin login successful."));
    }

    // POST api/v1/auth/refresh-token
    [HttpPost("refresh-token")]
    [Authorize]
    public async Task<IActionResult> RefreshToken([FromBody] RefreshTokenRequestDto dto)
    {
        var response = await _auth.RefreshTokenAsync(dto.Token);
        return Ok(ApiResponse<object>.Ok(response, "Token refreshed."));
    }

    [HttpPost("forgot-password")]
    public async Task<IActionResult> ForgotPassword([FromBody] ForgotPasswordDto dto)
    {
        await _auth.ForgotPasswordAsync(dto.Email);
        // Always return OK — never reveal if email exists
        return Ok(ApiResponse<string>.Ok("If that email exists, a reset link has been sent."));
    }
}

// Simple DTO for change password — put in DTOs/Request folder in real project
public record ChangePasswordDto(string CurrentPassword, string NewPassword);
