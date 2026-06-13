using GreenCarWash.Models.DTOs.Response;

namespace GreenCarWash.Services.Interfaces;

public interface IServicePlanService
{
    Task<IEnumerable<ServicePlanResponseDto>> GetAllActiveAsync();
    Task<ServicePlanResponseDto> GetByIdAsync(int id);
}
