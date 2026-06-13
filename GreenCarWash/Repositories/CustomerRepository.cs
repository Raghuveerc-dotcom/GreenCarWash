using GreenCarWash.Data;
using GreenCarWash.Models.Entities;
using GreenCarWash.Repositories.Interfaces;
using Microsoft.AspNetCore.Identity;

namespace GreenCarWash.Repositories;

public class CustomerRepository : ICustomerRepository
{
    private readonly AppDbContext _context;
    private readonly UserManager<ApplicationUser> _userManager;

    public CustomerRepository(AppDbContext context, UserManager<ApplicationUser> userManager)
    {
        _context = context;
        _userManager = userManager;
    }

    public async Task<ApplicationUser?> GetByIdAsync(string customerId)
    {
        return await _userManager.FindByIdAsync(customerId);
    }

    public async Task<IEnumerable<ApplicationUser>> GetAllActiveAsync()
    {
        var customers = await _userManager.GetUsersInRoleAsync("Customer");
        return customers.Where(c => c.IsActive);
    }

    public async Task<ApplicationUser?> GetByEmailAsync(string email)
    {
        var user = await _userManager.FindByEmailAsync(email);
        if (user == null) return null;
        var roles = await _userManager.GetRolesAsync(user);
        return roles.Contains("Customer") ? user : null;
    }

    public async Task UpdateAsync(ApplicationUser customer)
    {
        await _userManager.UpdateAsync(customer);
    }

    public async Task ToggleActiveAsync(string customerId)
    {
        var customer = await _userManager.FindByIdAsync(customerId);
        if (customer == null) return;
        customer.IsActive = !customer.IsActive;
        await _userManager.UpdateAsync(customer);
    }
}
