using GreenCarWash.Models.DTOs.Response;

namespace GreenCarWash.Services.Interfaces;

public interface IAddOnService
{
    Task<IEnumerable<AddOnResponseDto>> GetAllActiveAsync();
    Task<AddOnResponseDto> GetByIdAsync(int id);
}
