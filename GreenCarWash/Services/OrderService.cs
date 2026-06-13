using GreenCarWash.Models.DTOs.Response;
using GreenCarWash.Exceptions;
using GreenCarWash.Services.Interfaces;
using GreenCarWash.Models.Enums;
using GreenCarWash.Repositories.Interfaces;

namespace GreenCarWash.Services;

public class OrderService : IOrderService
{
    private readonly IOrderRepository _orderRepo;
    private readonly INotificationService _notifService;
    private readonly IEmailService _emailService;

    public OrderService(IOrderRepository orderRepo, INotificationService notifService, IEmailService emailService)
    {
        _orderRepo = orderRepo;
        _notifService = notifService;
        _emailService = emailService;
    }

    public async Task<IEnumerable<OrderResponseDto>> GetWasherOrdersAsync(string washerId)
    {
        var orders = await _orderRepo.GetByWasherIdAsync(washerId);
        return orders.Select(o => new OrderResponseDto
        {
            OrderId = o.OrderId,
            BookingId = o.BookingId,
            Status = o.Status.ToString(),
            StartedAt = o.StartedAt,
            CompletedAt = o.CompletedAt,
            Booking = new BookingResponseDto
            {
                BookingId = o.Booking.BookingId,
                ServiceAddress = o.Booking.ServiceAddress,
                Status = o.Booking.Status.ToString(),
                FinalAmount = o.Booking.FinalAmount,
                ServicePlanName = o.Booking.ServicePlan?.Name ?? "",
                BookingType = o.Booking.BookingType.ToString(),
                CreatedAt = o.Booking.CreatedAt
            }
        });
    }

    public async Task<OrderResponseDto> StartWashAsync(string washerId, int orderId)
    {
        var order = await _orderRepo.GetByIdAsync(orderId)
            ?? throw new NotFoundException("Order not found.");

        if (order.Booking.WasherId != washerId)
            throw new UnauthorizedException("This order is not assigned to you.");

        if (order.Status != BookingStatus.Accepted)
            throw new BusinessRuleException("Order must be Accepted before starting.");

        order.Status = BookingStatus.InProcess;
        order.StartedAt = DateTime.UtcNow;
        order.Booking.Status = BookingStatus.InProcess;

        await _orderRepo.UpdateAsync(order);

        await _notifService.SendAsync(order.Booking.CustomerId, "Wash Started",
            "Your car wash has started!", NotificationType.WashStarted);

        return new OrderResponseDto { OrderId = order.OrderId, BookingId = order.BookingId, Status = order.Status.ToString(), StartedAt = order.StartedAt };
    }

    public async Task<OrderResponseDto> CompleteWashAsync(string washerId, int orderId)
    {
        var order = await _orderRepo.GetByIdAsync(orderId)
            ?? throw new NotFoundException("Order not found.");

        if (order.Booking.WasherId != washerId)
            throw new UnauthorizedException("This order is not assigned to you.");

        if (order.Status != BookingStatus.InProcess)
            throw new BusinessRuleException("Order must be InProcess before completing.");

        order.Status = BookingStatus.Completed;
        order.CompletedAt = DateTime.UtcNow;
        order.Booking.Status = BookingStatus.Completed;

        await _orderRepo.UpdateAsync(order);

        await _notifService.SendAsync(order.Booking.CustomerId, "Wash Completed",
            "Your car wash is complete. Please leave a review!", NotificationType.WashCompleted);

        return new OrderResponseDto { OrderId = order.OrderId, BookingId = order.BookingId, Status = order.Status.ToString(), CompletedAt = order.CompletedAt };
    }

    public async Task SendInvoiceAsync(string washerId, int orderId)
    {
        var order = await _orderRepo.GetByIdAsync(orderId)
            ?? throw new NotFoundException("Order not found.");

        if (order.Booking.WasherId != washerId)
            throw new UnauthorizedException("This order is not assigned to you.");

        var customerEmail = order.Booking.Customer?.Email;
        if (!string.IsNullOrEmpty(customerEmail))
        {
            await _emailService.SendOrderInvoiceAsync(
                customerEmail,
                $"{order.Booking.Customer!.FirstName} {order.Booking.Customer.LastName}",
                order.BookingId,
                order.Booking.FinalAmount);
        }
    }
}
