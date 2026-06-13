using System.Security.Claims;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Moq;
using NUnit.Framework;
using GreenCarWash.Controllers;
using GreenCarWash.Services.Interfaces;
using GreenCarWash.Models.DTOs.Request;
using GreenCarWash.Models.DTOs.Response;
using GreenCarWash.Exceptions;

namespace GreenCarWash.Tests.Controllers;

[TestFixture]
public class BookingControllerTests
{
    private Mock<IBookingService>     _bookingService;
    private Mock<IServicePlanService> _planService;
    private Mock<IAddOnService>       _addOnService;
    private BookingController         _sut;
    private const string              FakeUserId = "user-guid-123";

    [SetUp]
    public void SetUp()
    {
        _bookingService = new Mock<IBookingService>();
        _planService    = new Mock<IServicePlanService>();
        _addOnService   = new Mock<IAddOnService>();

        // ── FIX: pass all 3 constructor parameters ────────────────
        _sut = new BookingController(
            _bookingService.Object,
            _planService.Object,
            _addOnService.Object);

        // Simulate authenticated user with JWT claims
        var claims    = new[] { new Claim(ClaimTypes.NameIdentifier, FakeUserId) };
        var identity  = new ClaimsIdentity(claims, "Test");
        var principal = new ClaimsPrincipal(identity);

        _sut.ControllerContext = new ControllerContext
        {
            HttpContext = new DefaultHttpContext { User = principal }
        };
    }

    // ── Test 1: Create booking returns 201 ───────────────────────
    [Test]
    public async Task Create_ValidRequest_Returns201()
    {
        var dto = new BookingRequestDto
        {
            CarId          = 1,
            ServicePlanId  = 1,
            ServiceAddress = "123 Main St"
        };

        _bookingService.Setup(s => s.CreateBookingAsync(dto, FakeUserId))
            .ReturnsAsync(new BookingResponseDto
            {
                BookingId      = 42,
                FinalAmount    = 299m,
                ServiceAddress = "123 Main St"
            });

        var actionResult = await _sut.Create(dto);

        // ── FIX: unwrap ActionResult<T> via .Result ──────────────
        var result = actionResult.Result as ObjectResult;

        Assert.That(result,             Is.Not.Null);
        Assert.That(result!.StatusCode, Is.EqualTo(201));
    }

    // ── Test 2: GetById returns 200 ──────────────────────────────
    [Test]
    public async Task GetById_ExistingId_Returns200()
    {
        _bookingService.Setup(s => s.GetByIdAsync(1, FakeUserId))
            .ReturnsAsync(new BookingResponseDto { BookingId = 1 });

        var actionResult = await _sut.GetById(1);

        // ── FIX: unwrap ActionResult<T> via .Result ──────────────
        var result = actionResult.Result as OkObjectResult;

        Assert.That(result,             Is.Not.Null);
        Assert.That(result!.StatusCode, Is.EqualTo(200));
    }

    // ── Test 3: GetById not found throws ─────────────────────────
    [Test]
    public void GetById_NonExistentId_ThrowsNotFoundException()
    {
        _bookingService.Setup(s => s.GetByIdAsync(999, FakeUserId))
            .ThrowsAsync(new NotFoundException("Booking", 999));

        Assert.ThrowsAsync<NotFoundException>(
            () => _sut.GetById(999));
    }

    // ── Test 4: Cancel returns 200 ───────────────────────────────
    [Test]
    public async Task Cancel_PendingBooking_Returns200()
    {
        _bookingService.Setup(s => s.CancelBookingAsync(1, FakeUserId))
            .Returns(Task.CompletedTask);

        var actionResult = await _sut.Cancel(1);

        // ── FIX: unwrap ActionResult<T> via .Result ──────────────
        var result = actionResult.Result as OkObjectResult;

        Assert.That(result,             Is.Not.Null);
        Assert.That(result!.StatusCode, Is.EqualTo(200));
    }

    // ── Test 5: Cancel accepted booking throws ───────────────────
    [Test]
    public void Cancel_AcceptedBooking_ThrowsBusinessRuleException()
    {
        _bookingService.Setup(s => s.CancelBookingAsync(1, FakeUserId))
            .ThrowsAsync(new BusinessRuleException(
                "Only Pending bookings can be cancelled."));

        Assert.ThrowsAsync<BusinessRuleException>(
            () => _sut.Cancel(1));
    }
}