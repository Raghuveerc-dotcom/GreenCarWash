using GreenCarWash.Data;
using GreenCarWash.Models.Entities;
using GreenCarWash.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace GreenCarWash.Repositories;

public class NotificationRepository : BaseRepository<Notification, int>, INotificationRepository
{
    private new readonly AppDbContext _context;

    public NotificationRepository(AppDbContext context) : base(context)
    {
        _context = context;
    }

    public async Task<IEnumerable<Notification>> GetByRecipientAsync(string recipientId)
    {
        return await _context.Notifications
            .Where(n => n.RecipientId == recipientId)
            .OrderByDescending(n => n.CreatedAt)
            .ToListAsync();
    }

    public async Task MarkAllReadAsync(string recipientId)
    {
        var notifications = await _context.Notifications
            .Where(n => n.RecipientId == recipientId && !n.IsRead)
            .ToListAsync();

        foreach (var n in notifications)
            n.IsRead = true;

        await _context.SaveChangesAsync();
    }

    public async Task<int> GetUnreadCountAsync(string recipientId)
    {
        return await _context.Notifications
            .CountAsync(n => n.RecipientId == recipientId && !n.IsRead);
    }
}
