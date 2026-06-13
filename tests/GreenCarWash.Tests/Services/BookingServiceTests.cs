using GreenCarWash.Models.DTOs.Request;
using GreenCarWash.Exceptions;
using GreenCarWash.Services.Interfaces;
using GreenCarWash.Services;
using GreenCarWash.Models.Entities;
using GreenCarWash.Models.Enums;
using GreenCarWash.Repositories.Interfaces;
using Microsoft.AspNetCore.Identity;
using GreenCarWash.Models.DTOs.Response;
using Moq;
using NUnit.Framework;

namespace GreenCarWash.Tests.Services;

[TestFixture]
public class BookingServiceTests
{
    private Mock<IBookingRepository>          _bookingRepo;
    private Mock<IServicePlanRepository>      _planRepo;
    private Mock<IAddOnRepository>            _addOnRepo;
    private Mock<IPromoCodeRepository>        _promoRepo;
    private Mock<IOrderRepository>            _orderRepo;
    private Mock<IEmailService>               _email;
    private Mock<UserManager<ApplicationUser>> _userManager;
    private BookingService _sut;

    [SetUp]
    public void SetUp()
    {
        _bookingRepo = new Mock<IBookingRepository>();
        _planRepo    = new Mock<IServicePlanRepository>();
        _addOnRepo   = new Mock<IAddOnRepository>();
        _promoRepo   = new Mock<IPromoCodeRepository>();
        _orderRepo   = new Mock<IOrderRepository>();
        _email       = new Mock<IEmailService>();

        var store = new Mock<IUserStore<ApplicationUser>>();
        _userManager = new Mock<UserManager<ApplicationUser>>(
            store.Object, null!, null!, null!, null!, null!, null!, null!, null!);

        // ── KEY FIX: always return empty list so .Where() never hits null ──
        _userManager
            .Setup(u => u.GetUsersInRoleAsync(It.IsAny<string>()))
            .ReturnsAsync(new List<ApplicationUser>());

        // ── Default: AddOnIds is empty — avoids null source on .Sum() ──
        _addOnRepo
            .Setup(a => a.GetByIdsAsync(It.IsAny<IList<int>>()))
            .ReturnsAsync(new List<AddOn>());

        // ── Default: UpdateAsync on promo doesn't throw ──
        _promoRepo
            .Setup(r => r.UpdateAsync(It.IsAny<PromoCode>()))
            .Returns(Task.CompletedTask);

        // ── Default: order creation always succeeds ──
        _orderRepo
            .Setup(o => o.AddAsync(It.IsAny<Order>()))
            .ReturnsAsync(new Order());

        _sut = new BookingService(
            _bookingRepo.Object, _planRepo.Object, _addOnRepo.Object,
            _promoRepo.Object,   _orderRepo.Object, _email.Object,
            _userManager.Object);
    }

    // ── TEST 1: Happy path ─────────────────────────────────────────────
    [Test]
    public async Task CreateBooking_ValidRequest_SavesAndSendsEmail()
    {
        _planRepo.Setup(p => p.GetByIdAsync(1))
                 .ReturnsAsync(new ServicePlan
                     { ServicePlanId = 1, Price = 30m, Name = "Basic" });

        _bookingRepo.Setup(r => r.AddAsync(It.IsAny<Booking>()))
                    .ReturnsAsync((Booking b) =>
                    {
                        b.BookingId = 99;
                        return b;
                    });

        _userManager.Setup(u => u.FindByIdAsync("user1"))
                    .ReturnsAsync(new ApplicationUser
                        { Id = "user1", FirstName = "John", Email = "j@test.com" });

        var dto = new BookingRequestDto
            { CarId = 1, ServicePlanId = 1, ServiceAddress = "5 Main St" };

        var result = await _sut.CreateBookingAsync(dto, "user1");

        Assert.That(result.BookingId,   Is.EqualTo(99));
        Assert.That(result.FinalAmount, Is.EqualTo(30m));

        _email.Verify(e => e.SendBookingConfirmationAsync(
            It.IsAny<ApplicationUser>(),
            It.IsAny<BookingResponseDto>()),
            Times.Once);
    }

    // ── TEST 2: Cannot cancel an accepted booking ──────────────────────
    [Test]
    public void CancelBooking_AlreadyAccepted_ThrowsBusinessRuleException()
    {
        _bookingRepo.Setup(r => r.GetByIdAsync(1))
                    .ReturnsAsync(new Booking
                        { BookingId = 1, CustomerId = "user1",
                          Status = BookingStatus.Accepted });

        Assert.ThrowsAsync<BusinessRuleException>(async () =>
            await _sut.CancelBookingAsync(1, "user1"));
    }

    // ── TEST 3: Fixed promo discount applied ───────────────────────────
    [Test]
    public async Task CreateBooking_WithFixedPromo_DiscountApplied()
    {
        _planRepo.Setup(p => p.GetByIdAsync(2))
                 .ReturnsAsync(new ServicePlan { Price = 50m, Name = "Premium" });

        _promoRepo.Setup(r => r.GetByCodeAsync("SAVE10"))
                  .ReturnsAsync(new PromoCode
                  {
                      IsActive      = true,
                      DiscountType  = DiscountType.Fixed,
                      DiscountValue = 10m,
                      UsedCount     = 0,
                      MaxUsageCount = 100,
                      ExpiryDate    = DateTime.UtcNow.AddDays(30)
                  });

        _bookingRepo.Setup(r => r.AddAsync(It.IsAny<Booking>()))
                    .ReturnsAsync((Booking b) => b);

        var dto = new BookingRequestDto
            { CarId = 1, ServicePlanId = 2,
              ServiceAddress = "5 Oak Ave", PromoCode = "SAVE10" };

        var result = await _sut.CreateBookingAsync(dto, "user1");

        Assert.That(result.FinalAmount,    Is.EqualTo(40m));  // 50 - 10
        Assert.That(result.DiscountAmount, Is.EqualTo(10m));
    }

    // ── TEST 4: Expired promo is rejected ─────────────────────────────
    [Test]
    public void CreateBooking_ExpiredPromo_ThrowsBusinessRuleException()
    {
        _planRepo.Setup(p => p.GetByIdAsync(1))
                 .ReturnsAsync(new ServicePlan { Price = 30m });

        _promoRepo.Setup(r => r.GetByCodeAsync("OLD"))
                  .ReturnsAsync(new PromoCode
                  {
                      IsActive   = true,
                      ExpiryDate = DateTime.UtcNow.AddDays(-1)  // expired
                  });

        var dto = new BookingRequestDto
            { CarId = 1, ServicePlanId = 1,
              ServiceAddress = "1 Test Rd", PromoCode = "OLD" };

        Assert.ThrowsAsync<BusinessRuleException>(async () =>
            await _sut.CreateBookingAsync(dto, "user1"));
    }

    // ── TEST 5: Percentage promo discount applied ──────────────────────
    [Test]
    public async Task CreateBooking_WithPercentagePromo_DiscountApplied()
    {
        _planRepo.Setup(p => p.GetByIdAsync(1))
                 .ReturnsAsync(new ServicePlan { Price = 100m, Name = "Full" });

        _promoRepo.Setup(r => r.GetByCodeAsync("PCT10"))
                  .ReturnsAsync(new PromoCode
                  {
                      IsActive      = true,
                      DiscountType  = DiscountType.Percentage,
                      DiscountValue = 10m,   // 10%
                      UsedCount     = 0,
                      MaxUsageCount = 50,
                      ExpiryDate    = DateTime.UtcNow.AddDays(10)
                  });

        _bookingRepo.Setup(r => r.AddAsync(It.IsAny<Booking>()))
                    .ReturnsAsync((Booking b) => b);

        var dto = new BookingRequestDto
            { CarId = 1, ServicePlanId = 1,
              ServiceAddress = "7 Test Ave", PromoCode = "PCT10" };

        var result = await _sut.CreateBookingAsync(dto, "user1");

        Assert.That(result.FinalAmount,    Is.EqualTo(90m));  // 100 - 10%
        Assert.That(result.DiscountAmount, Is.EqualTo(10m));
    }

    // ── TEST 6: Non-existent service plan throws ──────────────────────
    [Test]
    public void CreateBooking_InvalidServicePlan_ThrowsNotFoundException()
    {
        _planRepo.Setup(p => p.GetByIdAsync(999))
                 .ReturnsAsync((ServicePlan?)null);

        var dto = new BookingRequestDto
            { CarId = 1, ServicePlanId = 999, ServiceAddress = "Nowhere" };

        Assert.ThrowsAsync<NotFoundException>(async () =>
            await _sut.CreateBookingAsync(dto, "user1"));
    }
}