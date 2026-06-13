using GreenCarWash.Models.DTOs.Request;
using GreenCarWash.Models.DTOs.Response;
using GreenCarWash.Exceptions;
using GreenCarWash.Services.Interfaces;
using GreenCarWash.Models.Entities;
using GreenCarWash.Models.Enums;
using GreenCarWash.Repositories.Interfaces;
using Microsoft.AspNetCore.Identity;

namespace GreenCarWash.Services;

public class AdminService : IAdminService
{
    private readonly ICustomerRepository _customerRepo;
    private readonly IWasherRepository _washerRepo;
    private readonly IServicePlanRepository _spRepo;
    private readonly IAddOnRepository _addOnRepo;
    private readonly IPromoCodeRepository _promoRepo;
    private readonly IOrderRepository _orderRepo;
    private readonly INotificationService _notifService;
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly IBookingRepository _bookingRepo;
    private readonly IPaymentService _paymentService;

    public AdminService(
        ICustomerRepository customerRepo,
        IWasherRepository washerRepo,
        IBookingRepository bookingRepo,
        IServicePlanRepository spRepo,
        IAddOnRepository addOnRepo,
        IPromoCodeRepository promoRepo,
        IOrderRepository orderRepo,
        INotificationService notifService,
        UserManager<ApplicationUser> userManager,
        IPaymentService paymentService)
    {
        _customerRepo = customerRepo;
        _washerRepo = washerRepo;
        _spRepo = spRepo;
        _addOnRepo = addOnRepo;
        _bookingRepo  = bookingRepo;
        _promoRepo = promoRepo;
        _orderRepo = orderRepo;
        _notifService = notifService;
        _userManager = userManager;
        _paymentService = paymentService;
    }

    // ── CUSTOMERS ──────────────────────────────────────
    public async Task<IEnumerable<CustomerResponseDto>> GetAllCustomersAsync()
    {
        var customers = await _customerRepo.GetAllActiveAsync();
        return customers.Select(c => new CustomerResponseDto
        {
            CustomerId = c.Id,
            FullName = $"{c.FirstName} {c.LastName}",
            Email = c.Email ?? "",
            PhoneNumber = c.PhoneNumber,
            IsActive = c.IsActive,
            CreatedAt = c.CreatedAt
        });
    }

    public async Task<CustomerResponseDto> UpdateCustomerAsync(string customerId, UpdateProfileDto dto)
    {
        var user = await _customerRepo.GetByIdAsync(customerId)
            ?? throw new NotFoundException("Customer not found.");
        if (dto.FirstName != null) user.FirstName = dto.FirstName;
        if (dto.LastName != null) user.LastName = dto.LastName;
        if (dto.PhoneNumber != null) user.PhoneNumber = dto.PhoneNumber;
        await _customerRepo.UpdateAsync(user);
        return new CustomerResponseDto { CustomerId = user.Id, FullName = $"{user.FirstName} {user.LastName}", Email = user.Email ?? "", IsActive = user.IsActive, CreatedAt = user.CreatedAt };
    }

    public async Task ToggleCustomerAsync(string customerId)
    {
        await _customerRepo.ToggleActiveAsync(customerId);
    }

    // ── WASHERS ────────────────────────────────────────
    public async Task<IEnumerable<WasherResponseDto>> GetAllWashersAsync()
    {
        var washers = await _washerRepo.GetAllActiveAsync();
        return washers.Select(MapWasherToDto);
    }

    public async Task<WasherResponseDto> CreateWasherAsync(WasherRegisterDto dto)
    {
        var existing = await _userManager.FindByEmailAsync(dto.Email);
        if (existing != null) throw new DuplicateException("Email already registered.");

        var washer = new ApplicationUser
        {
            UserName = dto.Email,
            Email = dto.Email,
            FirstName = dto.FirstName,
            LastName = dto.LastName,
            PhoneNumber = dto.PhoneNumber,
            IsActive = true
        };
        var result = await _userManager.CreateAsync(washer, dto.Password);
        if (!result.Succeeded)
            throw new ValidationException(string.Join(", ", result.Errors.Select(e => e.Description)));
        await _userManager.AddToRoleAsync(washer, "Washer");
        return MapWasherToDto(washer);
    }

    public async Task<WasherResponseDto> UpdateWasherAsync(string washerId, UpdateProfileDto dto)
    {
        var washer = await _washerRepo.GetByIdAsync(washerId)
            ?? throw new NotFoundException("Washer not found.");
        if (dto.FirstName != null) washer.FirstName = dto.FirstName;
        if (dto.LastName != null) washer.LastName = dto.LastName;
        if (dto.PhoneNumber != null) washer.PhoneNumber = dto.PhoneNumber;
        await _washerRepo.UpdateAsync(washer);
        return MapWasherToDto(washer);
    }

    public async Task ToggleWasherAsync(string washerId)
    {
        await _washerRepo.ToggleActiveAsync(washerId);
    }

    // ── SERVICE PLANS ──────────────────────────────────
    public async Task<IEnumerable<ServicePlanResponseDto>> GetAllServicePlansAsync()
    {
        var plans = await _spRepo.GetAllAsync();
        return plans.Select(MapSPToDto);
    }

    public async Task<ServicePlanResponseDto> CreateServicePlanAsync(CreateServicePlanDto dto)
    {
        var plan = new ServicePlan { Name = dto.Name, Description = dto.Description, Price = dto.Price, DurationMinutes = dto.DurationMinutes, IsActive = true };
        await _spRepo.AddAsync(plan);
        return MapSPToDto(plan);
    }

    public async Task<ServicePlanResponseDto> UpdateServicePlanAsync(int id, UpdateServicePlanDto dto)
    {
        var plan = await _spRepo.GetByIdAsync(id) ?? throw new NotFoundException("Service plan not found.");
        plan.Name = dto.Name; plan.Description = dto.Description; plan.Price = dto.Price;
        plan.DurationMinutes = dto.DurationMinutes; plan.IsActive = dto.IsActive;
        await _spRepo.UpdateAsync(plan);
        return MapSPToDto(plan);
    }

    // ── ADD-ONS ────────────────────────────────────────
    public async Task<IEnumerable<AddOnResponseDto>> GetAllAddOnsAsync()
    {
        var addons = await _addOnRepo.GetAllAsync();
        return addons.Select(MapAddOnToDto);
    }

    public async Task<AddOnResponseDto> CreateAddOnAsync(CreateAddOnDto dto)
    {
        var a = new AddOn { Name = dto.Name, Description = dto.Description, Price = dto.Price, IsActive = true };
        await _addOnRepo.AddAsync(a);
        return MapAddOnToDto(a);
    }

    public async Task<AddOnResponseDto> UpdateAddOnAsync(int id, UpdateAddOnDto dto)
    {
        var a = await _addOnRepo.GetByIdAsync(id) ?? throw new NotFoundException("AddOn not found.");
        a.Name = dto.Name; a.Description = dto.Description; a.Price = dto.Price; a.IsActive = dto.IsActive;
        await _addOnRepo.UpdateAsync(a);
        return MapAddOnToDto(a);
    }

    // ── PROMO CODES ────────────────────────────────────
    public async Task<IEnumerable<PromoCodeResponseDto>> GetAllPromoCodesAsync()
    {
        var codes = await _promoRepo.GetAllAsync();
        return codes.Select(MapPromoToDto);
    }

    public async Task<PromoCodeResponseDto> CreatePromoCodeAsync(CreatePromoCodeDto dto)
    {
        var existing = await _promoRepo.GetByCodeAsync(dto.Code);
        if (existing != null) throw new DuplicateException("Promo code already exists.");
        var p = new PromoCode { Code = dto.Code, DiscountType = Enum.Parse<DiscountType>(dto.DiscountType), DiscountValue = dto.DiscountValue, ExpiryDate = dto.ExpiryDate, MaxUsageCount = dto.MaxUsageCount.GetValueOrDefault(), IsActive = true };
        await _promoRepo.AddAsync(p);
        return MapPromoToDto(p);
    }

    public async Task<PromoCodeResponseDto> UpdatePromoCodeAsync(int id, UpdatePromoCodeDto dto)
    {
        var p = await _promoRepo.GetByIdAsync(id) ?? throw new NotFoundException("Promo code not found.");
        p.Code = dto.Code; p.DiscountValue = dto.DiscountValue; p.ExpiryDate = dto.ExpiryDate;
        p.MaxUsageCount = dto.MaxUsageCount.GetValueOrDefault(); p.IsActive = dto.IsActive;
        await _promoRepo.UpdateAsync(p);
        return MapPromoToDto(p);
    }

    // ── ORDERS ─────────────────────────────────────────
    public async Task<IEnumerable<OrderResponseDto>> GetAllOrdersAsync(string? status = null)
    {
        IEnumerable<Order> orders;
        if (status != null && Enum.TryParse<BookingStatus>(status, true, out var parsed))
            orders = await _orderRepo.GetByStatusAsync(parsed);
        else
            orders = await _orderRepo.GetAllAsync();

        return orders.Select(o => new OrderResponseDto
        {
            OrderId = o.OrderId,
            BookingId = o.BookingId,
            Status = o.Status.ToString(),
            AssignedWasherId = o.AssignedById,
            StartedAt = o.StartedAt,
            CompletedAt = o.CompletedAt,
            AdminNotes = o.AdminNotes,
            Booking = new BookingResponseDto { BookingId = o.Booking.BookingId, ServiceAddress = o.Booking.ServiceAddress, Status = o.Booking.Status.ToString(), FinalAmount = o.Booking.FinalAmount, CreatedAt = o.Booking.CreatedAt, BookingType = o.Booking.BookingType.ToString(), ServicePlanName = o.Booking.ServicePlan?.Name ?? "" }
        });
    }

    public async Task<OrderResponseDto> AssignOrderAsync(int orderId, AssignWasherDto dto)
    {
        var order = await _orderRepo.GetByIdAsync(orderId)
            ?? throw new NotFoundException("Order not found.");

        // Load booking separately instead of relying on navigation property
        var booking = await _bookingRepo.GetByIdAsync(order.BookingId)
            ?? throw new NotFoundException("Booking not found.");

        // Verify washer exists
        var washer = await _userManager.FindByIdAsync(dto.WasherId)
            ?? throw new NotFoundException($"Washer {dto.WasherId} not found.");

        // Assign washer to both
        order.AssignedById   = dto.WasherId;
        order.Status         = BookingStatus.Accepted;
        booking.WasherId     = dto.WasherId;
        booking.Status       = BookingStatus.Accepted;
        booking.UpdatedAt    = DateTime.UtcNow;

        await _orderRepo.UpdateAsync(order);
        await _bookingRepo.UpdateAsync(booking);

        await _notifService.SendAsync(booking.CustomerId, "Washer Assigned",
            "A washer has been assigned to your booking.",
            NotificationType.BookingAccepted);

        await _notifService.SendAsync(dto.WasherId, "New Order Assigned",
            "Admin has assigned you a new wash order.",
            NotificationType.NewWashRequest);

        // Auto-create payment link
        try { await _paymentService.CreatePaymentLinkAsync(order.BookingId); }
        catch { }

        return new OrderResponseDto
        {
            OrderId          = order.OrderId,
            BookingId        = order.BookingId,
            Status           = order.Status.ToString(),
            AssignedWasherId = order.AssignedById
        };
    }

    // ── MAPPERS ────────────────────────────────────────
    private static WasherResponseDto MapWasherToDto(ApplicationUser w) => new()
    {
        WasherId = w.Id, FullName = $"{w.FirstName} {w.LastName}",
        Email = w.Email ?? "", PhoneNumber = w.PhoneNumber,
        AverageRating = w.AverageRating, TotalWaterSavedLtr = w.TotalWaterSavedLtr,
        IsActive = w.IsActive, CreatedAt = w.CreatedAt
    };

    private static ServicePlanResponseDto MapSPToDto(ServicePlan sp) => new()
    {
        ServicePlanId = sp.ServicePlanId, Name = sp.Name,
        Description = sp.Description, Price = sp.Price,
        DurationMinutes = sp.DurationMinutes, IsActive = sp.IsActive
    };

    private static AddOnResponseDto MapAddOnToDto(AddOn a) => new()
    {
        AddOnId = a.AddOnId, Name = a.Name,
        Description = a.Description, Price = a.Price, IsActive = a.IsActive
    };

    private static PromoCodeResponseDto MapPromoToDto(PromoCode p) => new()
    {
        PromoCodeId = p.PromoCodeId, Code = p.Code,
        DiscountType = p.DiscountType.ToString(), DiscountValue = p.DiscountValue,
        ExpiryDate = p.ExpiryDate, MaxUsageCount = p.MaxUsageCount,
        UsedCount = p.UsedCount, IsActive = p.IsActive
    };
}
