using GreenCarWash.Models.Enums;
using GreenCarWash.Repositories.Interfaces;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using Razorpay.Api;

namespace GreenCarWash.Services;

public class PaymentAutoVerificationService : BackgroundService
{
    private readonly IServiceScopeFactory _scopeFactory;

    public PaymentAutoVerificationService(
        IServiceScopeFactory scopeFactory)
    {
        _scopeFactory = scopeFactory;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                using var scope = _scopeFactory.CreateScope();
                var paymentRepo = scope.ServiceProvider.GetRequiredService<IPaymentRepository>();
                var bookingRepo = scope.ServiceProvider.GetRequiredService<IBookingRepository>();
                var emailService = scope.ServiceProvider.GetRequiredService<IEmailService>();
                var settings = scope.ServiceProvider.GetRequiredService<IOptions<RazorpaySettings>>();

                var pendingPayments = await paymentRepo.GetPendingRazorpayPaymentsAsync();

                foreach (var payment in pendingPayments)
                {
                    try
                    {
                        var client = new RazorpayClient(settings.Value.KeyId, settings.Value.KeySecret);
                        var link = client.PaymentLink.Fetch(payment.RazorpayOrderId!);
                        var razorpayStatus = (string)link["status"];

                        if (razorpayStatus == "paid")
                        {
                            payment.Status = PaymentStatus.Success;
                            payment.RazorpayPaymentId = link["payment_id"]?.ToString();
                            payment.ProcessedAt = DateTime.UtcNow;
                            await paymentRepo.UpdateAsync(payment);

                            var booking = await bookingRepo.GetByIdAsync(payment.BookingId);
                            if (booking != null)
                            {
                                booking.Status = BookingStatus.Completed;
                                booking.UpdatedAt = DateTime.UtcNow;
                                await bookingRepo.UpdateAsync(booking);
                            }

                            var customer = await scope.ServiceProvider
                                .GetRequiredService<Microsoft.AspNetCore.Identity.UserManager<Models.Entities.ApplicationUser>>()
                                .FindByIdAsync(booking?.CustomerId ?? "");
                            if (customer != null)
                                await emailService.SendReceiptAsync(payment, customer);
                        }
                        else if (razorpayStatus == "cancelled" || razorpayStatus == "expired")
                        {
                            payment.Status = PaymentStatus.Failed;
                            await paymentRepo.UpdateAsync(payment);
                        }
                    }
                    catch
                    {
                    }
                }
            }
            catch
            {
            }

            await Task.Delay(TimeSpan.FromSeconds(30), stoppingToken);
        }
    }
}
