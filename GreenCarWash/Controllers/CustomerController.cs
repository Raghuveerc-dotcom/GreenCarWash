using GreenCarWash.Models;
using GreenCarWash.Models.DTOs.Request;
using GreenCarWash.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace GreenCarWash.Controllers;

[ApiController]
[Route("api/v1/customers")]
[Authorize(Roles = "Customer")]
public class CustomerController : ControllerBase
{
    private readonly ICustomerService _customerService;

    public CustomerController(ICustomerService customerService)
    {
        _customerService = customerService;
    }

    // GET api/v1/customers/profile
    [HttpGet("profile")]
    public async Task<IActionResult> GetProfile()
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
        var profile = await _customerService.GetProfileAsync(userId);
        return Ok(ApiResponse<object>.Ok(profile));
    }

    // PUT api/v1/customers/profile
    [HttpPut("profile")]
    public async Task<IActionResult> UpdateProfile([FromBody] UpdateProfileDto dto)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
        var updated = await _customerService.UpdateProfileAsync(userId, dto);
        return Ok(ApiResponse<object>.Ok(updated, "Profile updated."));
    }

    // GET api/v1/customers/cars
    [HttpGet("cars")]
    public async Task<IActionResult> GetCars()
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
        var cars = await _customerService.GetCarsAsync(userId);
        return Ok(ApiResponse<object>.Ok(cars));
    }

    // POST api/v1/customers/cars
    [HttpPost("cars")]
    public async Task<IActionResult> AddCar([FromBody] CreateCarDto dto)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
        var car = await _customerService.AddCarAsync(userId, dto);
        return CreatedAtAction(nameof(GetCars), ApiResponse<object>.Created(car, "Car added."));
    }

    // PUT api/v1/customers/cars/{carId}
    [HttpPut("cars/{carId}")]
    public async Task<IActionResult> UpdateCar(int carId, [FromBody] CreateCarDto dto)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
        var car = await _customerService.UpdateCarAsync(userId, carId, dto);
        return Ok(ApiResponse<object>.Ok(car, "Car updated."));
    }

    // DELETE api/v1/customers/cars/{carId}
    [HttpDelete("cars/{carId}")]
    public async Task<IActionResult> DeleteCar(int carId)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
        await _customerService.DeleteCarAsync(userId, carId);
        return Ok(ApiResponse<object>.Ok(null!, "Car removed."));
    }

    // GET api/v1/customers/orders
    [HttpGet("orders")]
    public async Task<IActionResult> GetOrders()
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
        var orders = await _customerService.GetOrdersAsync(userId);
        return Ok(ApiResponse<object>.Ok(orders));
    }

    // GET api/v1/customers/orders/{id}
    [HttpGet("orders/{id}")]
    public async Task<IActionResult> GetOrder(int id)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
        var order = await _customerService.GetOrderByIdAsync(userId, id);
        return Ok(ApiResponse<object>.Ok(order));
    }

    // GET api/v1/customers/leaderboard
    [HttpGet("leaderboard")]
    public async Task<IActionResult> GetLeaderboard()
    {
        var leaderboard = await _customerService.GetLeaderboardAsync();
        return Ok(ApiResponse<object>.Ok(leaderboard));
    }
}
