using GreenCarWash.Models;
using GreenCarWash.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace GreenCarWash.Controllers;

[ApiController]
[Route("api/v1/notifications")]
[Authorize]
public class NotificationController : ControllerBase
{
    private readonly INotificationService _notifService;

    public NotificationController(INotificationService notifService)
    {
        _notifService = notifService;
    }

    // GET api/v1/notifications
    [HttpGet]
    public async Task<IActionResult> GetMyNotifications()
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
        var notifications = await _notifService.GetMyNotificationsAsync(userId);
        return Ok(ApiResponse<object>.Ok(notifications));
    }

    // PUT api/v1/notifications/{id}/read
    [HttpPut("{id}/read")]
    public async Task<IActionResult> MarkAsRead(int id)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
        await _notifService.MarkAsReadAsync(userId, id);
        return Ok(ApiResponse<object>.Ok(null!, "Marked as read."));
    }

    // PUT api/v1/notifications/read-all
    [HttpPut("read-all")]
    public async Task<IActionResult> MarkAllAsRead()
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
        await _notifService.MarkAllAsReadAsync(userId);
        return Ok(ApiResponse<object>.Ok(null!, "All notifications marked as read."));
    }
}
