using GreenCarWash.Data;
using GreenCarWash.Models.Entities;
using GreenCarWash.Repositories.Interfaces;
using Microsoft.AspNetCore.Identity;

namespace GreenCarWash.Repositories;

public class WasherRepository : IWasherRepository
{
    private readonly AppDbContext _context;
    private readonly UserManager<ApplicationUser> _userManager;

    public WasherRepository(AppDbContext context, UserManager<ApplicationUser> userManager)
    {
        _context = context;
        _userManager = userManager;
    }

    public async Task<ApplicationUser?> GetByIdAsync(string washerId)
    {
        return await _userManager.FindByIdAsync(washerId);
    }

    public async Task<IEnumerable<ApplicationUser>> GetAllActiveAsync()
    {
        var washers = await _userManager.GetUsersInRoleAsync("Washer");
        return washers.Where(w => w.IsActive);
    }

    public async Task<ApplicationUser?> GetByEmailAsync(string email)
    {
        var user = await _userManager.FindByEmailAsync(email);
        if (user == null) return null;
        var roles = await _userManager.GetRolesAsync(user);
        return roles.Contains("Washer") ? user : null;
    }

    public async Task UpdateAsync(ApplicationUser washer)
    {
        await _userManager.UpdateAsync(washer);
    }

    public async Task ToggleActiveAsync(string washerId)
    {
        var washer = await _userManager.FindByIdAsync(washerId);
        if (washer == null) return;
        washer.IsActive = !washer.IsActive;
        await _userManager.UpdateAsync(washer);
    }
}
