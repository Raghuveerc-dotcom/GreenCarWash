using GreenCarWash.Models.DTOs.Request;
using GreenCarWash.Models.DTOs.Response;

namespace GreenCarWash.Services.Interfaces;

public interface IBookingService
{
    Task<BookingResponseDto> CreateBookingAsync(BookingRequestDto dto, string customerId);
    Task<BookingResponseDto> GetByIdAsync(int bookingId, string requestingUserId);
    Task<IList<BookingResponseDto>> GetCustomerBookingsAsync(string customerId);
    Task CancelBookingAsync(int bookingId, string customerId);
    Task<PromoValidationResponseDto> ValidatePromoCodeAsync(string customerId, ValidatePromoDto dto);
}
