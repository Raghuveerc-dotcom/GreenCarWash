using GreenCarWash.Models.Entities;

namespace GreenCarWash.Repositories.Interfaces;

public interface IServicePlanRepository : IRepository<ServicePlan, int>
{
    Task<IEnumerable<ServicePlan>> GetActiveAsync();
}
