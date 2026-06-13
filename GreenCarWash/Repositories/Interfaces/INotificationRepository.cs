using GreenCarWash.Models.Entities;

namespace GreenCarWash.Repositories.Interfaces;

public interface INotificationRepository : IRepository<Notification, int>
{
    Task<IEnumerable<Notification>> GetByRecipientAsync(string recipientId);
    Task MarkAllReadAsync(string recipientId);
    Task<int> GetUnreadCountAsync(string recipientId);
}
