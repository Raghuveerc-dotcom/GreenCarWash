using GreenCarWash.Models.DTOs.Request;
using GreenCarWash.Models.DTOs.Response;
using GreenCarWash.Exceptions;
using GreenCarWash.Services.Interfaces;
using GreenCarWash.Models.Entities;
using GreenCarWash.Models.Enums;
using GreenCarWash.Repositories.Interfaces;
using Microsoft.AspNetCore.Identity;

namespace GreenCarWash.Services;

public class BookingService : IBookingService
{
    private readonly IBookingRepository _bookingRepo;
    private readonly IServicePlanRepository _planRepo;
    private readonly IAddOnRepository _addOnRepo;
    private readonly IPromoCodeRepository _promoRepo;
    private readonly IOrderRepository _orderRepo;
    private readonly IEmailService _email;
    private readonly UserManager<ApplicationUser> _userManager;

    public BookingService(
        IBookingRepository bookingRepo,
        IServicePlanRepository planRepo,
        IAddOnRepository addOnRepo,
        IPromoCodeRepository promoRepo,
        IOrderRepository orderRepo,
        IEmailService email,
        UserManager<ApplicationUser> userManager)
    {
        _bookingRepo = bookingRepo;
        _planRepo = planRepo;
        _addOnRepo = addOnRepo;
        _promoRepo = promoRepo;
        _orderRepo = orderRepo;
        _email = email;
        _userManager = userManager;
    }

    public async Task<BookingResponseDto> CreateBookingAsync(
        BookingRequestDto dto, string customerId)
    {
        // 1. Get service plan and calculate base price
        var plan = await _planRepo.GetByIdAsync(dto.ServicePlanId)
            ?? throw new NotFoundException("ServicePlan", dto.ServicePlanId);

        decimal total = plan.Price;

        // 2. Sum add-on prices
        var addOns = await _addOnRepo.GetByIdsAsync(dto.AddOnIds);
        total += addOns.Sum(a => a.Price);

        // 3. Apply promo code if provided
        decimal discount = 0m;
        int? promoId = null;
        if (!string.IsNullOrWhiteSpace(dto.PromoCode))
        {
            var promo = await _promoRepo.GetByCodeAsync(dto.PromoCode)
                ?? throw new NotFoundException("PromoCode", dto.PromoCode);

            ValidatePromoCode(promo);

            discount = promo.DiscountType == DiscountType.Percentage
                ? total * (promo.DiscountValue / 100m)
                : promo.DiscountValue;

            promoId = promo.PromoCodeId;
            promo.UsedCount++;
            await _promoRepo.UpdateAsync(promo);
        }

        // 4. Build and save the booking
        var booking = new Booking
        {
            CustomerId = customerId,
            CarId = dto.CarId,
            ServicePlanId = dto.ServicePlanId,
            PromoCodeId = promoId,
            ServiceAddress = dto.ServiceAddress,
            Latitude = dto.Latitude,
            Longitude = dto.Longitude,
            ScheduledAt = dto.ScheduledAt,
            BookingType = dto.ScheduledAt.HasValue ? BookingType.ScheduleLater : BookingType.WashNow,
            Status = BookingStatus.Pending,
            TotalAmount = total,
            DiscountAmount = discount,
            FinalAmount = total - discount,
            CustomerNotes = dto.CustomerNotes,
        };

        var saved = await _bookingRepo.AddAsync(booking);

        if (addOns.Any())
        {
            foreach (var addOn in addOns)
                saved.BookingAddOns.Add(new BookingAddOn
                {
                    BookingId = saved.BookingId,  // ← real ID now exists
                    AddOnId   = addOn.AddOnId
                });
            await _bookingRepo.UpdateAsync(saved);
        }

        // 5. Create linked order record
        await _orderRepo.AddAsync(new Order { BookingId = saved.BookingId });

        // 6. Send confirmation email (fire-and-log — won't fail booking on SMTP error)
        var customer = await _userManager.FindByIdAsync(customerId);
        if (customer != null)
        {
            var responseDto = MapToResponseDto(saved, plan, addOns.ToList());
            await _email.SendBookingConfirmationAsync(customer, responseDto);
        }

        // After AddAsync — notify all active washers of new request
        var washers = await _userManager.GetUsersInRoleAsync("Washer");
        var activeWashers = washers.Where(w => w.IsActive).ToList();

        var bookingResponse = new BookingResponseDto
        {
            BookingId       = saved.BookingId,
            ServicePlanName = plan.Name,
            ServiceAddress  = booking.ServiceAddress,
            FinalAmount     = booking.FinalAmount,
            ScheduledAt     = booking.ScheduledAt
        };

        foreach (var washer in activeWashers)
            _ = Task.Run(() => _email.SendNewWashRequestAsync(washer, bookingResponse));

        return MapToResponseDto(saved, plan, addOns.ToList());
    }


    public async Task<PromoValidationResponseDto> ValidatePromoCodeAsync(string customerId, ValidatePromoDto dto)
    {
        var promo = await _promoRepo.GetByCodeAsync(dto.Code);

        if (promo == null || !promo.IsActive)
            return new PromoValidationResponseDto
            {
                IsValid = false,
                DiscountAmount = 0,
                Message = "Promo code is invalid or inactive."
            };

        if (promo.ExpiryDate.HasValue && promo.ExpiryDate.Value < DateTime.UtcNow)
            return new PromoValidationResponseDto
            {
                IsValid = false,
                DiscountAmount = 0,
                Message = "Promo code has expired."
            };

        if (promo.MaxUsageCount != 0 && promo.UsedCount >= promo.MaxUsageCount)
            return new PromoValidationResponseDto
            {
                IsValid = false,
                DiscountAmount = 0,
                Message = "Promo code usage limit has been reached."
            };

        // Calculate discount
        decimal discount = promo.DiscountType == DiscountType.Percentage
            ? Math.Round(dto.BookingTotal * (promo.DiscountValue / 100), 2)
            : Math.Min(promo.DiscountValue, dto.BookingTotal);

        return new PromoValidationResponseDto
        {
            IsValid = true,
            DiscountAmount = discount,
            Message = $"Promo code applied: {promo.DiscountType} discount of {promo.DiscountValue}."
        };
    }


    public async Task CancelBookingAsync(int bookingId, string customerId)
    {
        var booking = await _bookingRepo.GetByIdAsync(bookingId)
            ?? throw new NotFoundException("Booking", bookingId);

        if (booking.CustomerId != customerId)
            throw new UnauthorizedException("You can only cancel your own bookings.");

        if (booking.Status != BookingStatus.Pending)
            throw new BusinessRuleException(
                "Only Pending bookings can be cancelled. " +
                $"Current status: {booking.Status}");

        booking.Status = BookingStatus.Cancelled;
        booking.UpdatedAt = DateTime.UtcNow;
        await _bookingRepo.UpdateAsync(booking);
        // After status is set to Cancelled and saved
        var customer = await _userManager.FindByIdAsync(booking.CustomerId);
        if (customer != null)
            _ = Task.Run(() => _email.SendBookingCancelledAsync(customer, booking.BookingId, "Customer"));
    }

    public async Task<BookingResponseDto> GetByIdAsync(int bookingId, string requestingUserId)
    {
        var booking = await _bookingRepo.GetByIdAsync(bookingId)
            ?? throw new NotFoundException("Booking", bookingId);

        return new BookingResponseDto
        {
            BookingId = booking.BookingId,
            Status = booking.Status.ToString(),
            BookingType = booking.BookingType.ToString(),
            ServiceAddress = booking.ServiceAddress,
            ServicePlanName = booking.ServicePlan?.Name ?? "",
            FinalAmount = booking.FinalAmount,
            TotalAmount = booking.TotalAmount,
            DiscountAmount = booking.DiscountAmount,
            WasherName = booking.Washer != null
                ? $"{booking.Washer.FirstName} {booking.Washer.LastName}" : null,
            WasherPhone = booking.Washer?.PhoneNumber,
            ScheduledAt = booking.ScheduledAt,
            CustomerNotes = booking.CustomerNotes,
            CreatedAt = booking.CreatedAt,
            AddOnNames = booking.BookingAddOns
                .Select(ba => ba.AddOn?.Name ?? "").ToList()
        };
    }

    public async Task<IList<BookingResponseDto>> GetCustomerBookingsAsync(string customerId)
    {
        var bookings = await _bookingRepo.GetByCustomerIdWithDetailsAsync(customerId);
        return bookings.Select(b => new BookingResponseDto
        {
            BookingId = b.BookingId,
            Status = b.Status.ToString(),
            ServiceAddress = b.ServiceAddress,
            FinalAmount = b.FinalAmount,
            CreatedAt = b.CreatedAt
        }).ToList();
    }

    private static void ValidatePromoCode(PromoCode promo)
    {
        if (!promo.IsActive)
            throw new BusinessRuleException("This promo code is no longer active.");
        if (promo.ExpiryDate.HasValue && promo.ExpiryDate < DateTime.UtcNow)
            throw new BusinessRuleException("This promo code has expired.");
        if (promo.MaxUsageCount > 0 && promo.UsedCount >= promo.MaxUsageCount)
            throw new BusinessRuleException("This promo code has reached its usage limit.");
    }

    private static BookingResponseDto MapToResponseDto(
        Booking b, ServicePlan plan, IList<AddOn> addOns) => new()
    {
        BookingId = b.BookingId,
        Status = b.Status.ToString(),
        BookingType = b.BookingType.ToString(),
        ServiceAddress = b.ServiceAddress,
        ServicePlanName = plan.Name,
        TotalAmount = b.TotalAmount,
        DiscountAmount = b.DiscountAmount,
        FinalAmount = b.FinalAmount,
        ScheduledAt = b.ScheduledAt,
        CustomerNotes = b.CustomerNotes,
        CreatedAt = b.CreatedAt,
        AddOnNames = addOns.Select(a => a.Name).ToList()
    };
}
