using GreenCarWash.Models.DTOs.Response;
using GreenCarWash.Exceptions;
using GreenCarWash.Services.Interfaces;
using GreenCarWash.Models.Entities;
using GreenCarWash.Models.Enums;
using GreenCarWash.Repositories.Interfaces;

namespace GreenCarWash.Services;

public class NotificationService : INotificationService
{
    private readonly INotificationRepository _repo;

    public NotificationService(INotificationRepository repo)
    {
        _repo = repo;
    }

    public async Task<IEnumerable<NotificationResponseDto>> GetMyNotificationsAsync(string userId)
    {
        var notifications = await _repo.GetByRecipientAsync(userId);
        return notifications.Select(n => new NotificationResponseDto
        {
            NotificationId = n.NotificationId,
            Title = n.Title ?? "",
            Message = n.Message ?? "",
            Type = n.Type.ToString(),
            IsRead = n.IsRead,
            CreatedAt = n.CreatedAt
        });
    }

    public async Task MarkAsReadAsync(string userId, int notificationId)
    {
        var n = await _repo.GetByIdAsync(notificationId)
            ?? throw new NotFoundException($"Notification {notificationId} not found.");
        if (n.RecipientId != userId)
            throw new UnauthorizedException("You cannot mark another user's notification.");

        n.IsRead = true;
        await _repo.UpdateAsync(n);
    }

    public async Task MarkAllAsReadAsync(string userId)
    {
        await _repo.MarkAllReadAsync(userId);
    }

    public async Task SendAsync(string recipientId, string title, string message, NotificationType type)
    {
        var notification = new Notification
        {
            RecipientId = recipientId,
            Title = title,
            Message = message,
            Type = type,
            IsRead = false,
            CreatedAt = DateTime.UtcNow
        };
        await _repo.AddAsync(notification);
    }
}
