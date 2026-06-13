using GreenCarWash.Models.DTOs.Response;
using GreenCarWash.Exceptions;
using GreenCarWash.Services.Interfaces;
using GreenCarWash.Repositories.Interfaces;

namespace GreenCarWash.Services;

public class ServicePlanService : IServicePlanService
{
    private readonly IServicePlanRepository _repo;
    public ServicePlanService(IServicePlanRepository repo) => _repo = repo;

    public async Task<IEnumerable<ServicePlanResponseDto>> GetAllActiveAsync()
    {
        var plans = await _repo.GetAllAsync();
        return plans.Where(p => p.IsActive).Select(p => new ServicePlanResponseDto
        {
            ServicePlanId   = p.ServicePlanId,
            Name            = p.Name,
            Description     = p.Description,
            Price           = p.Price,
            DurationMinutes = p.DurationMinutes,
            IsActive        = p.IsActive
        });
    }

    public async Task<ServicePlanResponseDto> GetByIdAsync(int id)
    {
        var p = await _repo.GetByIdAsync(id)
            ?? throw new NotFoundException("ServicePlan", id.ToString());
        return new ServicePlanResponseDto
        {
            ServicePlanId   = p.ServicePlanId,
            Name            = p.Name,
            Description     = p.Description,
            Price           = p.Price,
            DurationMinutes = p.DurationMinutes,
            IsActive        = p.IsActive
        };
    }
}
