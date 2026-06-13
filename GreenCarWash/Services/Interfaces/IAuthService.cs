using GreenCarWash.Models.DTOs.Request;
using GreenCarWash.Models.DTOs.Response;

namespace GreenCarWash.Services.Interfaces;

public interface IAuthService
{
    Task<AuthResponseDto> RegisterAsync(RegisterRequestDto dto);
    Task<AuthResponseDto> RegisterWasherAsync(WasherRegisterDto dto);
    Task<AuthResponseDto> LoginAsync(LoginRequestDto dto);
    Task<AuthResponseDto> WasherLoginAsync(LoginRequestDto dto);
    Task<AuthResponseDto> AdminLoginAsync(LoginRequestDto dto);
    Task<AuthResponseDto> RefreshTokenAsync(string expiredToken);
    Task ChangePasswordAsync(string userId, string currentPassword, string newPassword);
    Task ForgotPasswordAsync(string email);
}
