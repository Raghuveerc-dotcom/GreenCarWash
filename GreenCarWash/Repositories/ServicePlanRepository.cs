using GreenCarWash.Data;
using GreenCarWash.Models.Entities;
using GreenCarWash.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace GreenCarWash.Repositories;

public class ServicePlanRepository : BaseRepository<ServicePlan, int>, IServicePlanRepository
{
    private new readonly AppDbContext _context;

    public ServicePlanRepository(AppDbContext context) : base(context)
    {
        _context = context;
    }

    public async Task<IEnumerable<ServicePlan>> GetActiveAsync()
    {
        return await _context.ServicePlans
            .Where(sp => sp.IsActive)
            .OrderBy(sp => sp.Price)
            .ToListAsync();
    }
}
