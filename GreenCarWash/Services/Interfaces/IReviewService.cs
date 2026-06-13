using GreenCarWash.Models.DTOs.Request;
using GreenCarWash.Models.DTOs.Response;

namespace GreenCarWash.Services.Interfaces;

public interface IReviewService
{
    Task<ReviewResponseDto> SubmitReviewAsync(string reviewerId, ReviewRequestDto dto);
    Task<IEnumerable<ReviewResponseDto>> GetWasherReviewsAsync(string washerId);
    Task<IEnumerable<ReviewResponseDto>> GetBookingReviewsAsync(string customerId, int bookingId);
}
