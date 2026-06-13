using GreenCarWash.Models.DTOs.Response;
using GreenCarWash.Models.DTOs.Request;

namespace GreenCarWash.Services.Interfaces;

public interface IWasherService
{
    Task<IList<BookingResponseDto>> GetPendingRequestsAsync();
    Task AcceptRequestAsync(int bookingId, string washerId);
    Task DeclineRequestAsync(int bookingId, string washerId);
    Task StartWashAsync(int bookingId, string washerId);
    Task CompleteWashAsync(int bookingId, string washerId, string? afterPhotoUrl);
    Task<WasherResponseDto> GetProfileAsync(string washerId);
    Task<WasherResponseDto> UpdateProfileAsync(string washerId, UpdateProfileDto dto);
}
