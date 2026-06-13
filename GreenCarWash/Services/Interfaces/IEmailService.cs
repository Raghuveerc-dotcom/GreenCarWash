using GreenCarWash.Models.Entities;

namespace GreenCarWash.Services.Interfaces;

public interface IEmailService
{
    // Core send — all typed methods call this internally
    Task SendAsync(string toEmail, string subject, string htmlBody);

    Task SendWelcomeAsync(ApplicationUser user);
    Task SendBookingConfirmationAsync(ApplicationUser customer, BookingResponseDto booking);
    Task SendWasherAssignedAsync(ApplicationUser customer, ApplicationUser washer, int bookingId);
    Task SendWashStartedAsync(ApplicationUser customer, int bookingId);
    Task SendReceiptAsync(Payment payment, ApplicationUser customer);
    Task SendPaymentFailedAsync(ApplicationUser customer, int bookingId);
    Task SendScheduledReminderAsync(ApplicationUser washer, Booking booking);
    Task SendReviewReceivedAsync(ApplicationUser washer, byte rating);
    Task SendOrderInvoiceAsync(string toEmail, string customerName, int bookingId, decimal amount);
    Task SendBookingDeclinedAsync(ApplicationUser customer, int bookingId, string reason);
    Task SendWashCompletedAsync(ApplicationUser customer, int bookingId, string? photoUrl);
    Task SendPaymentConfirmedAsync(ApplicationUser customer, int bookingId, decimal amount);
    Task SendBookingCancelledAsync(ApplicationUser customer, int bookingId, string cancelledBy);
    Task SendNewWashRequestAsync(ApplicationUser washer, BookingResponseDto booking);
    Task SendPasswordResetAsync(ApplicationUser user, string resetLink);
    Task SendAccountDeactivatedAsync(ApplicationUser user, string reason);
    Task SendPaymentLinkAsync(ApplicationUser customer, int bookingId, string paymentLinkUrl, decimal amount);
}
