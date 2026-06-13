using GreenCarWash.Models.DTOs.Response;

namespace GreenCarWash.Services.Interfaces;

public interface IOrderService
{
    Task<IEnumerable<OrderResponseDto>> GetWasherOrdersAsync(string washerId);
    Task<OrderResponseDto> StartWashAsync(string washerId, int orderId);
    Task<OrderResponseDto> CompleteWashAsync(string washerId, int orderId);
    Task SendInvoiceAsync(string washerId, int orderId);
}
