using GreenCarWash.Repositories.Interfaces;
using GreenCarWash.Services.Interfaces;
using GreenCarWash.Models.DTOs.Response;
using GreenCarWash.Exceptions;

namespace GreenCarWash.Services;

public class AddOnService : IAddOnService
{
    private readonly IAddOnRepository _repo;
    public AddOnService(IAddOnRepository repo) => _repo = repo;

    public async Task<IEnumerable<AddOnResponseDto>> GetAllActiveAsync()
    {
        var addOns = await _repo.GetAllAsync();
        return addOns.Where(a => a.IsActive).Select(a => new AddOnResponseDto
        {
            AddOnId = a.AddOnId,
            Name = a.Name,
            Price = a.Price,
            IsActive = a.IsActive
        });
    }

    public async Task<AddOnResponseDto> GetByIdAsync(int id)
    {
        var a = await _repo.GetByIdAsync(id)
            ?? throw new NotFoundException("AddOn", id.ToString());
        return new AddOnResponseDto
        {
            AddOnId = a.AddOnId,
            Name = a.Name,
            Price = a.Price,
            IsActive = a.IsActive
        };
    }
}
