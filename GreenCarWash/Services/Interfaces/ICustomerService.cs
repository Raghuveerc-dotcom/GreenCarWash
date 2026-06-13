using GreenCarWash.Models.DTOs.Request;
using GreenCarWash.Models.DTOs.Response;

namespace GreenCarWash.Services.Interfaces;

public interface ICustomerService
{
    Task<CustomerResponseDto> GetProfileAsync(string customerId);
    Task<CustomerResponseDto> UpdateProfileAsync(string customerId, UpdateProfileDto dto);
    Task<IEnumerable<CarResponseDto>> GetCarsAsync(string customerId);
    Task<CarResponseDto> AddCarAsync(string customerId, CreateCarDto dto);
    Task<CarResponseDto> UpdateCarAsync(string customerId, int carId, CreateCarDto dto);
    Task DeleteCarAsync(string customerId, int carId);
    Task<IEnumerable<BookingResponseDto>> GetOrdersAsync(string customerId);
    Task<BookingResponseDto> GetOrderByIdAsync(string customerId, int bookingId);
    Task<IEnumerable<LeaderboardEntryDto>> GetLeaderboardAsync();
}
