using System.ComponentModel.DataAnnotations;
using GreenCarWash.Models.Enums;

namespace GreenCarWash.Models.Entities;

public class Notification
{
    public int NotificationId { get; set; }

    [Required]
    public string RecipientId { get; set; } = string.Empty;  // FK → ApplicationUser.Id

    [Required, MaxLength(200)]
    public string? Title { get; set; } = string.Empty;

    [Required, MaxLength(1000)]
    public string? Message { get; set; } = string.Empty;

    public NotificationType Type { get; set; }

    [MaxLength(20)]
    public string Channel { get; set; } = "Email";  // Email or InApp

    public bool IsRead { get; set; } = false;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public ApplicationUser Recipient { get; set; } = null!;
}
