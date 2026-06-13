using GreenCarWash.Models;
using GreenCarWash.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace GreenCarWash.Controllers;

[ApiController]
[Route("api/v1/washers/orders")]
[Authorize(Roles = "Washer")]
public class OrderController : ControllerBase
{
    private readonly IOrderService _orderService;

    public OrderController(IOrderService orderService)
    {
        _orderService = orderService;
    }

    // GET api/v1/washers/orders
    [HttpGet]
    public async Task<IActionResult> GetMyOrders()
    {
        var washerId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
        var orders = await _orderService.GetWasherOrdersAsync(washerId);
        return Ok(ApiResponse<object>.Ok(orders));
    }

    // POST api/v1/washers/orders/{id}/start
    /*[HttpPost("{id}/start")]
    public async Task<IActionResult> StartWash(int id)
    {
        var washerId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
        var order = await _orderService.StartWashAsync(washerId, id);
        return Ok(ApiResponse<object>.Ok(order, "Wash started."));
    }

    // POST api/v1/washers/orders/{id}/complete
    [HttpPost("{id}/complete")]
    public async Task<IActionResult> CompleteWash(int id)
    {
        var washerId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
        var order = await _orderService.CompleteWashAsync(washerId, id);
        return Ok(ApiResponse<object>.Ok(order, "Wash completed."));
    }*/

    // POST api/v1/washers/orders/{id}/invoice
    [HttpPost("{id}/invoice")]
    public async Task<IActionResult> SendInvoice(int id)
    {
        var washerId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
        await _orderService.SendInvoiceAsync(washerId, id);
        return Ok(ApiResponse<object>.Ok(null!, "Invoice sent to customer."));
    }
}
