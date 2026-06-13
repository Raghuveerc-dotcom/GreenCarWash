using GreenCarWash.Models.DTOs.Request;
using GreenCarWash.Models.DTOs.Response;
using GreenCarWash.Exceptions;
using GreenCarWash.Services.Interfaces;
using GreenCarWash.Models.Entities;
using GreenCarWash.Models.Enums;
using GreenCarWash.Repositories.Interfaces;

namespace GreenCarWash.Services;

public class ReviewService : IReviewService
{
    private readonly IReviewRepository _reviewRepo;
    private readonly IBookingRepository _bookingRepo;

    public ReviewService(IReviewRepository reviewRepo, IBookingRepository bookingRepo)
    {
        _reviewRepo = reviewRepo;
        _bookingRepo = bookingRepo;
    }

    public async Task<ReviewResponseDto> SubmitReviewAsync(string reviewerId, ReviewRequestDto dto)
    {
        var booking = await _bookingRepo.GetByIdAsync(dto.BookingId)
            ?? throw new NotFoundException($"Booking {dto.BookingId} not found.");

        if (booking.Status != BookingStatus.Completed)
            throw new BusinessRuleException("You can only review a completed booking.");

        // Determine reviewer role
        string reviewerRole = booking.CustomerId == reviewerId ? "Customer" : "Washer";

        var review = new Review
        {
            BookingId = dto.BookingId,
            ReviewerId = reviewerId,
            RevieweeId = dto.RevieweeId.ToString(),
            ReviewerRole = reviewerRole,
            Rating = (byte)dto.Rating,
            Comments = dto.Comments,
            CreatedAt = DateTime.UtcNow
        };

        await _reviewRepo.AddAsync(review);

        return new ReviewResponseDto
        {
            ReviewId = review.ReviewId,
            BookingId = review.BookingId,
            ReviewerId = review.ReviewerId,
            ReviewerName = "",
            RevieweeId = review.RevieweeId,
            ReviewerRole = review.ReviewerRole,
            Rating = review.Rating,
            Comments = review.Comments,
            CreatedAt = review.CreatedAt
        };
    }

    public async Task<IEnumerable<ReviewResponseDto>> GetWasherReviewsAsync(string washerId)
    {
        var reviews = await _reviewRepo.GetByRevieweeIdAsync(washerId);
        return reviews.Select(r => new ReviewResponseDto
        {
            ReviewId = r.ReviewId,
            BookingId = r.BookingId,
            ReviewerId = r.ReviewerId,
            ReviewerRole = r.ReviewerRole,
            Rating = r.Rating,
            Comments = r.Comments,
            CreatedAt = r.CreatedAt
        });
    }

    public async Task<IEnumerable<ReviewResponseDto>> GetBookingReviewsAsync(string customerId, int bookingId)
    {
        var booking = await _bookingRepo.GetByIdAsync(bookingId)
            ?? throw new NotFoundException($"Booking {bookingId} not found.");
        if (booking.CustomerId != customerId)
            throw new UnauthorizedException("You cannot view reviews for this booking.");

        var reviews = await _reviewRepo.GetByBookingIdAsync(bookingId);
        return reviews.Select(r => new ReviewResponseDto
        {
            ReviewId = r.ReviewId,
            BookingId = r.BookingId,
            ReviewerId = r.ReviewerId,
            ReviewerRole = r.ReviewerRole,
            Rating = r.Rating,
            Comments = r.Comments,
            CreatedAt = r.CreatedAt
        });
    }
}
