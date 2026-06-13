using GreenCarWash.Models.DTOs.Response;
using GreenCarWash.Models.Enums;

namespace GreenCarWash.Services.Interfaces;

public interface INotificationService
{
    Task<IEnumerable<NotificationResponseDto>> GetMyNotificationsAsync(string userId);
    Task MarkAsReadAsync(string userId, int notificationId);
    Task MarkAllAsReadAsync(string userId);
    Task SendAsync(string recipientId, string title, string message, NotificationType type);
}
