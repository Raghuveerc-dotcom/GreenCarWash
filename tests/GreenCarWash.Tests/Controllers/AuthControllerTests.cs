using System.Security.Claims;
using Microsoft.AspNetCore.Mvc;
using Moq;
using NUnit.Framework;
using GreenCarWash.Controllers;
using GreenCarWash.Services.Interfaces;
using GreenCarWash.Models.DTOs.Request;
using GreenCarWash.Models.DTOs.Response;

namespace GreenCarWash.Tests.Controllers;

[TestFixture]
public class AuthControllerTests
{
    private Mock<IAuthService> _authService;
    private AuthController     _sut;

    [SetUp]
    public void SetUp()
    {
        _authService = new Mock<IAuthService>();
        _sut         = new AuthController(_authService.Object);
    }

    // ── Test 1: Register returns 201 ─────────────────────────────
    [Test]
    public async Task Register_ValidDto_Returns201WithToken()
    {
        var dto = new RegisterRequestDto
        {
            FirstName   = "Test",
            LastName    = "User",
            Email       = "test@example.com",
            Password    = "Test@1234",
            PhoneNumber = "9999999999"
        };

        _authService.Setup(s => s.RegisterAsync(dto))
            .ReturnsAsync(new AuthResponseDto
            {
                Token    = "fake-jwt-token",
                Role     = "Customer",
                UserId   = "user-guid-123",
                FullName = "Test User"
            });

        var actionResult = await _sut.Register(dto);

        // ── FIX: unwrap ActionResult<T> via .Result ──────────────
        var result = actionResult.Result as ObjectResult;

        Assert.That(result,             Is.Not.Null);
        Assert.That(result!.StatusCode, Is.EqualTo(201));
    }

    // ── Test 2: Login returns 200 ─────────────────────────────────
    [Test]
    public async Task Login_ValidCredentials_Returns200WithToken()
    {
        var dto = new LoginRequestDto
        {
            Email    = "test@example.com",
            Password = "Test@1234"
        };

        _authService.Setup(s => s.LoginAsync(dto))
            .ReturnsAsync(new AuthResponseDto
            {
                Token  = "fake-jwt-token",
                Role   = "Customer",
                UserId = "user-guid-123"
            });

        var actionResult = await _sut.Login(dto);

        // ── FIX: unwrap ActionResult<T> via .Result ──────────────
        var result = actionResult.Result as OkObjectResult;

        Assert.That(result,             Is.Not.Null);
        Assert.That(result!.StatusCode, Is.EqualTo(200));
    }

    // ── Test 3: Register invalid model returns 400 ────────────────
    [Test]
    public async Task Register_InvalidModel_Returns400()
    {
        _sut.ModelState.AddModelError("Email", "Email is required");

        var actionResult = await _sut.Register(new RegisterRequestDto());

        // ── FIX: unwrap ActionResult<T> via .Result ──────────────
        var result = actionResult.Result as BadRequestObjectResult;

        Assert.That(result,             Is.Not.Null);
        Assert.That(result!.StatusCode, Is.EqualTo(400));

        _authService.Verify(s =>
            s.RegisterAsync(It.IsAny<RegisterRequestDto>()), Times.Never);
    }
}