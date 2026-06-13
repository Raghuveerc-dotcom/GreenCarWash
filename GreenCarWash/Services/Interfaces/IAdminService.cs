using GreenCarWash.Models.DTOs.Request;
using GreenCarWash.Models.DTOs.Response;

namespace GreenCarWash.Services.Interfaces;

public interface IAdminService
{
    // Customers
    Task<IEnumerable<CustomerResponseDto>> GetAllCustomersAsync();
    Task<CustomerResponseDto> UpdateCustomerAsync(string customerId, UpdateProfileDto dto);
    Task ToggleCustomerAsync(string customerId);

    // Washers
    Task<IEnumerable<WasherResponseDto>> GetAllWashersAsync();
    Task<WasherResponseDto> CreateWasherAsync(WasherRegisterDto dto);
    Task<WasherResponseDto> UpdateWasherAsync(string washerId, UpdateProfileDto dto);
    Task ToggleWasherAsync(string washerId);

    // Service Plans
    Task<IEnumerable<ServicePlanResponseDto>> GetAllServicePlansAsync();
    Task<ServicePlanResponseDto> CreateServicePlanAsync(CreateServicePlanDto dto);
    Task<ServicePlanResponseDto> UpdateServicePlanAsync(int id, UpdateServicePlanDto dto);

    // Add-Ons
    Task<IEnumerable<AddOnResponseDto>> GetAllAddOnsAsync();
    Task<AddOnResponseDto> CreateAddOnAsync(CreateAddOnDto dto);
    Task<AddOnResponseDto> UpdateAddOnAsync(int id, UpdateAddOnDto dto);

    // Promo Codes
    Task<IEnumerable<PromoCodeResponseDto>> GetAllPromoCodesAsync();
    Task<PromoCodeResponseDto> CreatePromoCodeAsync(CreatePromoCodeDto dto);
    Task<PromoCodeResponseDto> UpdatePromoCodeAsync(int id, UpdatePromoCodeDto dto);

    // Orders
    Task<IEnumerable<OrderResponseDto>> GetAllOrdersAsync(string? status = null);
    Task<OrderResponseDto> AssignOrderAsync(int orderId, AssignWasherDto dto);
}
