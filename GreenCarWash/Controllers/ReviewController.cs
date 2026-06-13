using GreenCarWash.Models;
using GreenCarWash.Models.DTOs.Request;
using GreenCarWash.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace GreenCarWash.Controllers;

[ApiController]
[Route("api/v1/reviews")]
public class ReviewController : ControllerBase
{
    private readonly IReviewService _reviewService;

    public ReviewController(IReviewService reviewService)
    {
        _reviewService = reviewService;
    }

    // POST api/v1/reviews
    [HttpPost]
    [Authorize(Roles = "Customer,Washer")]
    public async Task<IActionResult> SubmitReview([FromBody] ReviewRequestDto dto)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
        var review = await _reviewService.SubmitReviewAsync(userId, dto);
        return CreatedAtAction(nameof(GetWasherReviews), new { id = review.RevieweeId }, ApiResponse<object>.Created(review, "Review submitted."));
    }

    // GET api/v1/reviews/washer/{id}
    [HttpGet("washer/{id}")]
    [AllowAnonymous]
    public async Task<IActionResult> GetWasherReviews(string id)
    {
        var reviews = await _reviewService.GetWasherReviewsAsync(id);
        return Ok(ApiResponse<object>.Ok(reviews));
    }

    // GET api/v1/reviews/booking/{id}
    [HttpGet("booking/{id}")]
    [Authorize(Roles = "Customer")]
    public async Task<IActionResult> GetBookingReviews(int id)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
        var reviews = await _reviewService.GetBookingReviewsAsync(userId, id);
        return Ok(ApiResponse<object>.Ok(reviews));
    }
}
