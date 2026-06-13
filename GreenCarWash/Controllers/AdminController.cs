using GreenCarWash.Models;
using GreenCarWash.Models.DTOs.Request;
using GreenCarWash.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GreenCarWash.Controllers;

[ApiController]
[Route("api/v1/admin")]
[Authorize(Roles = "Admin")]
public class AdminController : ControllerBase
{
    private readonly IAdminService _adminService;

    public AdminController(IAdminService adminService)
    {
        _adminService = adminService;
    }

    // ─── CUSTOMERS ────────────────────────────────────
    [HttpGet("customers")]
    public async Task<IActionResult> GetCustomers()
        => Ok(ApiResponse<object>.Ok(await _adminService.GetAllCustomersAsync()));

    [HttpPut("customers/{id}")]
    public async Task<IActionResult> UpdateCustomer(string id, [FromBody] UpdateProfileDto dto)
        => Ok(ApiResponse<object>.Ok(await _adminService.UpdateCustomerAsync(id, dto), "Customer updated."));

    [HttpPost("customers/{id}/toggle")]
    public async Task<IActionResult> ToggleCustomer(string id)
    {
        await _adminService.ToggleCustomerAsync(id);
        return Ok(ApiResponse<object>.Ok(null!, "Customer status toggled."));
    }

    // ─── WASHERS ──────────────────────────────────────
    [HttpGet("washers")]
    public async Task<IActionResult> GetWashers()
        => Ok(ApiResponse<object>.Ok(await _adminService.GetAllWashersAsync()));

    [HttpPost("washers")]
    public async Task<IActionResult> CreateWasher([FromBody] WasherRegisterDto dto)
        => Ok(ApiResponse<object>.Created(await _adminService.CreateWasherAsync(dto), "Washer created."));

    [HttpPut("washers/{id}")]
    public async Task<IActionResult> UpdateWasher(string id, [FromBody] UpdateProfileDto dto)
        => Ok(ApiResponse<object>.Ok(await _adminService.UpdateWasherAsync(id, dto), "Washer updated."));

    [HttpPost("washers/{id}/toggle")]
    public async Task<IActionResult> ToggleWasher(string id)
    {
        await _adminService.ToggleWasherAsync(id);
        return Ok(ApiResponse<object>.Ok(null!, "Washer status toggled."));
    }

    // ─── SERVICE PLANS ────────────────────────────────
    [HttpGet("service-plans")]
    public async Task<IActionResult> GetServicePlans()
        => Ok(ApiResponse<object>.Ok(await _adminService.GetAllServicePlansAsync()));

    [HttpPost("service-plans")]
    public async Task<IActionResult> CreateServicePlan([FromBody] CreateServicePlanDto dto)
        => Ok(ApiResponse<object>.Created(await _adminService.CreateServicePlanAsync(dto), "Service plan created."));

    [HttpPut("service-plans/{id}")]
    public async Task<IActionResult> UpdateServicePlan(int id, [FromBody] UpdateServicePlanDto dto)
        => Ok(ApiResponse<object>.Ok(await _adminService.UpdateServicePlanAsync(id, dto), "Service plan updated."));

    // ─── ADD-ONS ──────────────────────────────────────
    [HttpGet("addons")]
    public async Task<IActionResult> GetAddOns()
        => Ok(ApiResponse<object>.Ok(await _adminService.GetAllAddOnsAsync()));

    [HttpPost("addons")]
    public async Task<IActionResult> CreateAddOn([FromBody] CreateAddOnDto dto)
        => Ok(ApiResponse<object>.Created(await _adminService.CreateAddOnAsync(dto), "AddOn created."));

    [HttpPut("addons/{id}")]
    public async Task<IActionResult> UpdateAddOn(int id, [FromBody] UpdateAddOnDto dto)
        => Ok(ApiResponse<object>.Ok(await _adminService.UpdateAddOnAsync(id, dto), "AddOn updated."));

    // ─── PROMO CODES ──────────────────────────────────
    [HttpGet("promo-codes")]
    public async Task<IActionResult> GetPromoCodes()
        => Ok(ApiResponse<object>.Ok(await _adminService.GetAllPromoCodesAsync()));

    [HttpPost("promo-codes")]
    public async Task<IActionResult> CreatePromoCode([FromBody] CreatePromoCodeDto dto)
        => Ok(ApiResponse<object>.Created(await _adminService.CreatePromoCodeAsync(dto), "Promo code created."));

    [HttpPut("promo-codes/{id}")]
    public async Task<IActionResult> UpdatePromoCode(int id, [FromBody] UpdatePromoCodeDto dto)
        => Ok(ApiResponse<object>.Ok(await _adminService.UpdatePromoCodeAsync(id, dto), "Promo code updated."));

    // ─── ORDERS ───────────────────────────────────────
    [HttpGet("orders")]
    public async Task<IActionResult> GetOrders([FromQuery] string? status = null)
        => Ok(ApiResponse<object>.Ok(await _adminService.GetAllOrdersAsync(status)));

    [HttpPost("orders/{id}/assign")]
    public async Task<IActionResult> AssignOrder(int id, [FromBody] AssignWasherDto dto)
        => Ok(ApiResponse<object>.Ok(await _adminService.AssignOrderAsync(id, dto), "Washer assigned."));
}
