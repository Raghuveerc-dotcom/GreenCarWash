using GreenCarWash.Exceptions;
using GreenCarWash.Services.Interfaces;
using GreenCarWash.Models.Entities;
using GreenCarWash.Models.Enums;
using GreenCarWash.Repositories.Interfaces;
using Microsoft.AspNetCore.Identity;
using GreenCarWash.Models.DTOs.Request;
using GreenCarWash.Models.DTOs.Response;

namespace GreenCarWash.Services;

public class WasherService : IWasherService
{
    private readonly IBookingRepository _bookingRepo;
    private readonly IOrderRepository _orderRepo;
    private readonly IEmailService _email;
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly IWasherRepository _washerRepo;
    private readonly IPaymentService _paymentService;

    public WasherService(IBookingRepository bookingRepo, IOrderRepository orderRepo,
        IEmailService email, UserManager<ApplicationUser> userManager, IWasherRepository washerRepo,
        IPaymentService paymentService)
    {
        _bookingRepo = bookingRepo;
        _orderRepo = orderRepo;
        _email = email;
        _userManager = userManager;
        _washerRepo  = washerRepo;
        _paymentService = paymentService;
    }

    public async Task AcceptRequestAsync(int bookingId, string washerId)
    {
        var booking = await _bookingRepo.GetByIdAsync(bookingId)
            ?? throw new NotFoundException("Booking", bookingId);

        if (booking.Status != BookingStatus.Pending)
            throw new BusinessRuleException(
                $"Cannot accept a booking with status {booking.Status}.");

        booking.WasherId = washerId;
        booking.Status = BookingStatus.Accepted;
        booking.UpdatedAt = DateTime.UtcNow;
        await _bookingRepo.UpdateAsync(booking);

        // Update linked order
        var order = await _orderRepo.GetByBookingIdAsync(bookingId);
        if (order != null) { order.Status = BookingStatus.Accepted; await _orderRepo.UpdateAsync(order); }

        // Email customer
        var customer = await _userManager.FindByIdAsync(booking.CustomerId);
        var washer = await _userManager.FindByIdAsync(washerId);
        if (customer != null && washer != null)
            await _email.SendWasherAssignedAsync(customer, washer, bookingId);

        // Auto-create payment link
        try { await _paymentService.CreatePaymentLinkAsync(bookingId); }
        catch { }
    }

    public async Task DeclineRequestAsync(int bookingId, string washerId)
    {
        var booking = await _bookingRepo.GetByIdAsync(bookingId)
            ?? throw new NotFoundException("Booking", bookingId);

        if (booking.Status != BookingStatus.Pending)
            throw new BusinessRuleException("Only pending bookings can be declined.");

        // After booking status set to Declined/Pending and saved
        var customer = await _userManager.FindByIdAsync(booking.CustomerId);
        if (customer != null)
            _ = Task.Run(() => _email.SendBookingDeclinedAsync(
                customer, booking.BookingId, "Washer unavailable"));

        // Booking stays Pending — another washer can still accept it
        booking.UpdatedAt = DateTime.UtcNow;
        await _bookingRepo.UpdateAsync(booking);
    }

    public async Task StartWashAsync(int bookingId, string washerId)
    {
        var booking = await _bookingRepo.GetByIdAsync(bookingId)
            ?? throw new NotFoundException("Booking", bookingId);

        if (booking.WasherId != washerId)
            throw new UnauthorizedException("This booking is not assigned to you.");

        if (booking.Status != BookingStatus.Accepted)
            throw new BusinessRuleException(
                "Booking must be Accepted before starting.");

        booking.Status = BookingStatus.InProcess;
        booking.UpdatedAt = DateTime.UtcNow;
        await _bookingRepo.UpdateAsync(booking);

        var order = await _orderRepo.GetByBookingIdAsync(bookingId);
        if (order != null)
        {
            order.Status = BookingStatus.InProcess;
            order.StartedAt = DateTime.UtcNow;
            await _orderRepo.UpdateAsync(order);
        }

        var customer = await _userManager.FindByIdAsync(booking.CustomerId);
        if (customer != null)
            await _email.SendWashStartedAsync(customer, bookingId);
    }

    public async Task CompleteWashAsync(int bookingId, string washerId, string? afterPhotoUrl)
    {
        var booking = await _bookingRepo.GetByIdAsync(bookingId)
            ?? throw new NotFoundException("Booking", bookingId);

        if (booking.WasherId != washerId)
            throw new UnauthorizedException("This booking is not assigned to you.");

        if (booking.Status != BookingStatus.InProcess)
            throw new BusinessRuleException("Booking must be InProcess before completing.");

        booking.Status = BookingStatus.Completed;
        booking.UpdatedAt = DateTime.UtcNow;
        await _bookingRepo.UpdateAsync(booking);

        // After booking status set to Completed and saved
        var customer = await _userManager.FindByIdAsync(booking.CustomerId);
        if (customer != null)
            _ = Task.Run(() => _email.SendWashCompletedAsync(
                customer, bookingId, afterPhotoUrl));

        var order = await _orderRepo.GetByBookingIdAsync(bookingId);
        if (order != null)
        {
            order.Status = BookingStatus.Completed;
            order.CompletedAt = DateTime.UtcNow;
            await _orderRepo.UpdateAsync(order);
        }
    }

    public async Task<IList<BookingResponseDto>> GetPendingRequestsAsync()
    {
        var bookings = await _bookingRepo.GetByStatusWithDetailsAsync(BookingStatus.Pending);
        return bookings.Select(b => new BookingResponseDto
        {
            BookingId = b.BookingId,
            Status = b.Status.ToString(),
            ServiceAddress = b.ServiceAddress,
            ServicePlanName = b.ServicePlan?.Name ?? "",
            FinalAmount = b.FinalAmount,
            ScheduledAt = b.ScheduledAt,
            CreatedAt = b.CreatedAt
        }).ToList();
    }

    public async Task<WasherResponseDto> GetProfileAsync(string washerId)
    {
        var washer = await _washerRepo.GetByIdAsync(washerId)
            ?? throw new NotFoundException("Washer not found.");

        return new WasherResponseDto
        {
            WasherId = washer.Id,
            FullName = $"{washer.FirstName} {washer.LastName}",
            Email = washer.Email ?? "",
            PhoneNumber = washer.PhoneNumber,
            ProfileImageUrl = washer.ProfileImageUrl,
            AverageRating = washer.AverageRating,
            TotalWaterSavedLtr = washer.TotalWaterSavedLtr,
            IsActive = washer.IsActive,
            CreatedAt = washer.CreatedAt
        };
    }

    public async Task<WasherResponseDto> UpdateProfileAsync(string washerId, UpdateProfileDto dto)
    {
        var washer = await _washerRepo.GetByIdAsync(washerId)
            ?? throw new NotFoundException("Washer not found.");

        if (dto.FirstName != null) washer.FirstName = dto.FirstName;
        if (dto.LastName != null) washer.LastName = dto.LastName;
        if (dto.PhoneNumber != null) washer.PhoneNumber = dto.PhoneNumber;
        if (dto.ProfileImageUrl != null) washer.ProfileImageUrl = dto.ProfileImageUrl;

        await _washerRepo.UpdateAsync(washer);

        return new WasherResponseDto
        {
            WasherId = washer.Id,
            FullName = $"{washer.FirstName} {washer.LastName}",
            Email = washer.Email ?? "",
            PhoneNumber = washer.PhoneNumber,
            ProfileImageUrl = washer.ProfileImageUrl,
            AverageRating = washer.AverageRating,
            TotalWaterSavedLtr = washer.TotalWaterSavedLtr,
            IsActive = washer.IsActive,
            CreatedAt = washer.CreatedAt
        };
    }
}
