using System.Net;
using System.Net.Mail;
using GreenCarWash.Models.DTOs.Response;
using GreenCarWash.Services.Interfaces;
using GreenCarWash.Models.Entities;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace GreenCarWash.Services;

public class SmtpSettings
{
    public string Host        { get; set; } = string.Empty;
    public int    Port        { get; set; } = 587;
    public string Username    { get; set; } = string.Empty;
    public string Password    { get; set; } = string.Empty;
    public string FromAddress { get; set; } = string.Empty;
    public string FromName    { get; set; } = "GreenCarWash";
}

public class SmtpEmailService : IEmailService
{
    private readonly SmtpSettings _cfg;
    private readonly ILogger<SmtpEmailService> _logger;

    public SmtpEmailService(IOptions<SmtpSettings> cfg, ILogger<SmtpEmailService> logger)
    { _cfg = cfg.Value; _logger = logger; }

    // ── BASE LAYOUT ───────────────────────────────────────────────────
    private static string Layout(string accentColor, string heroEmoji, string heroTitle, string bodyHtml) => $"""
        <!DOCTYPE html>
        <html lang="en">
        <head>
          <meta charset="UTF-8"/>
          <meta name="viewport" content="width=device-width,initial-scale=1"/>
          <title>{heroTitle}</title>
        </head>
        <body style="margin:0;padding:0;background:#f0f4f8;font-family:'Segoe UI',Arial,sans-serif;">
          <table width="100%" cellpadding="0" cellspacing="0" style="background:#f0f4f8;padding:32px 0;">
            <tr><td align="center">
              <table width="600" cellpadding="0" cellspacing="0" style="background:#ffffff;border-radius:16px;overflow:hidden;box-shadow:0 4px 24px rgba(0,0,0,0.10);">

                <!-- HEADER -->
                <tr>
                  <td style="background:linear-gradient(135deg,{accentColor} 0%,#0d7a5f 100%);padding:36px 40px;text-align:center;">
                    <div style="font-size:48px;margin-bottom:8px;">{heroEmoji}</div>
                    <div style="color:#ffffff;font-size:13px;font-weight:600;letter-spacing:3px;text-transform:uppercase;opacity:0.85;">GreenCarWash</div>
                    <div style="color:#ffffff;font-size:26px;font-weight:700;margin-top:8px;">{heroTitle}</div>
                  </td>
                </tr>

                <!-- BODY -->
                <tr>
                  <td style="padding:36px 40px;">
                    {bodyHtml}
                  </td>
                </tr>

                <!-- FOOTER -->
                <tr>
                  <td style="background:#f8fafc;padding:24px 40px;border-top:1px solid #e8ecf0;text-align:center;">
                    <div style="font-size:20px;margin-bottom:8px;">🌿 🚗 💧</div>
                    <div style="color:#64748b;font-size:12px;line-height:1.6;">
                      <strong style="color:#1e293b;">GreenCarWash</strong> — Eco-friendly car washing, delivered to your door.<br/>
                      Questions? Reply to this email or contact <a href="mailto:support@greencarwash.com" style="color:{accentColor};">support@greencarwash.com</a><br/>
                      <span style="opacity:0.6;">© {DateTime.UtcNow.Year} GreenCarWash. All rights reserved.</span>
                    </div>
                  </td>
                </tr>

              </table>
            </td></tr>
          </table>
        </body>
        </html>
        """;

    // ── INFO ROW HELPER ───────────────────────────────────────────────
    private static string Row(string label, string value, string accent = "#1abc9c") =>
        $"""
        <tr>
          <td style="padding:10px 16px;background:#f8fafc;border-radius:8px;color:#64748b;font-size:13px;font-weight:600;width:40%;">{label}</td>
          <td style="padding:10px 16px;background:#f8fafc;border-radius:8px;color:#1e293b;font-size:14px;font-weight:500;">{value}</td>
        </tr>
        <tr><td colspan="2" style="height:4px;"></td></tr>
        """;

    private static string InfoTable(string rows) =>
        $"""<table width="100%" cellpadding="0" cellspacing="0" style="margin:20px 0;">{rows}</table>""";

    private static string Button(string text, string href, string color = "#1abc9c") =>
        $"""
        <div style="text-align:center;margin:28px 0;">
          <a href="{href}" style="background:{color};color:#ffffff;text-decoration:none;
             padding:14px 36px;border-radius:50px;font-size:15px;font-weight:700;
             display:inline-block;letter-spacing:0.5px;">
            {text}
          </a>
        </div>
        """;

    private static string Badge(string text, string bg, string fg = "#ffffff") =>
        $"""<span style="background:{bg};color:{fg};padding:4px 12px;border-radius:20px;font-size:12px;font-weight:700;">{text}</span>""";

    // ── CORE SEND ─────────────────────────────────────────────────────
    public async Task SendAsync(string toEmail, string subject, string htmlBody)
    {
        try
        {
            using var client = new SmtpClient(_cfg.Host, _cfg.Port)
            {
                Credentials = new NetworkCredential(_cfg.Username, _cfg.Password),
                EnableSsl = true,
                Timeout = 10_000
            };
            using var mail = new MailMessage
            {
                From = new MailAddress(_cfg.FromAddress, _cfg.FromName),
                Subject = subject,
                Body = htmlBody,
                IsBodyHtml = true
            };
            mail.To.Add(new MailAddress(toEmail));
            await client.SendMailAsync(mail);
            _logger.LogInformation("✅ Email sent → {To} | {Subject}", toEmail, subject);
        }
        catch (SmtpException ex)
        {
            _logger.LogError(ex, "❌ SMTP failed → {To}", toEmail);
        }
    }

    // ── WELCOME ───────────────────────────────────────────────────────
    public async Task SendWelcomeAsync(ApplicationUser user)
    {
        var body = Layout("#1abc9c", "🎉", $"Welcome, {user.FirstName}!", $"""
            <p style="color:#1e293b;font-size:16px;line-height:1.7;margin:0 0 20px;">
              Hi <strong>{user.FirstName}</strong>, welcome to <strong>GreenCarWash</strong>! 🚗✨<br/>
              We're thrilled to have you on board. Your account is all set and ready to go.
            </p>

            <div style="background:#f0fdf4;border-left:4px solid #1abc9c;border-radius:8px;padding:20px;margin:20px 0;">
              <div style="font-size:15px;font-weight:700;color:#166534;margin-bottom:12px;">🌟 What you can do now:</div>
              <div style="color:#15803d;font-size:14px;line-height:2.0;">
                🚘 &nbsp; Add your vehicles to your profile<br/>
                📅 &nbsp; Book an on-demand or scheduled car wash<br/>
                ♻️ &nbsp; Track your eco-savings (water saved!)<br/>
                ⭐ &nbsp; Rate your washer after every session
              </div>
            </div>

            <div style="background:#fffbeb;border:1px solid #fde68a;border-radius:8px;padding:16px;margin:20px 0;text-align:center;">
              <span style="font-size:14px;color:#92400e;">🎁 <strong>First Wash Special:</strong> Use code <strong style="color:#d97706;font-size:16px;">WELCOME10</strong> for 10% off your first booking!</span>
            </div>

            {Button("Book Your First Wash 🚿", "https://greencarwash.com/book", "#1abc9c")}

            <p style="color:#94a3b8;font-size:13px;text-align:center;margin-top:8px;">
              Need help? We're here 24/7 at <a href="mailto:support@greencarwash.com" style="color:#1abc9c;">support@greencarwash.com</a>
            </p>
            """);

        await SendAsync(user.Email!, $"🎉 Welcome to GreenCarWash, {user.FirstName}!", body);
    }

    // ── BOOKING CONFIRMATION ──────────────────────────────────────────
    public async Task SendBookingConfirmationAsync(ApplicationUser customer, BookingResponseDto booking)
    {
        var body = Layout("#2563eb", "✔️", "Booking Confirmed!", $"""
            <p style="color:#1e293b;font-size:16px;line-height:1.7;margin:0 0 20px;">
              Hi <strong>{customer.FirstName}</strong>! 🎊<br/>
              Your car wash has been successfully booked. Sit back and relax — we've got you covered!
            </p>

            <div style="background:#eff6ff;border-radius:12px;padding:24px;margin:20px 0;">
              <div style="font-size:15px;font-weight:700;color:#1d4ed8;margin-bottom:16px;">📋 Booking Details</div>
              {InfoTable(
                Row("🔖 Booking ID", $"#{booking.BookingId}") +
                Row("🧽 Service", booking.ServicePlanName) +
                Row("📍 Address", booking.ServiceAddress) +
                Row("💰 Total Amount", $"₹{booking.FinalAmount:F2}") +
                Row("📊 Status", Badge("Confirmed", "#2563eb"))
              )}
            </div>

            <div style="background:#f0fdf4;border-radius:12px;padding:20px;margin:20px 0;text-align:center;">
              <div style="font-size:13px;color:#166534;line-height:1.8;">
                ♻️ <strong>Eco Fact:</strong> Our waterless wash saves up to <strong>150 litres</strong> of water per session!<br/>
                🌍 Thank you for choosing a greener planet.
              </div>
            </div>

            {Button("View My Booking 📱", "https://greencarwash.com/bookings", "#2563eb")}

            <p style="color:#94a3b8;font-size:13px;text-align:center;">
              Need to cancel or reschedule? You have until 2 hours before your appointment.
            </p>
            """);

        await SendAsync(customer.Email!, $"✅ Booking Confirmed — #{booking.BookingId}", body);
    }

    // ── WASHER ASSIGNED ───────────────────────────────────────────────
    public async Task SendWasherAssignedAsync(ApplicationUser customer, ApplicationUser washer, int bookingId)
    {
        var body = Layout("#7c3aed", "🧑‍🔧", "Your Washer Is On The Way!", $"""
            <p style="color:#1e293b;font-size:16px;line-height:1.7;margin:0 0 20px;">
              Hi <strong>{customer.FirstName}</strong>! 🚗💨<br/>
              Great news — a professional washer has been assigned to your booking.
            </p>

            <div style="background:#f5f3ff;border-radius:12px;padding:24px;margin:20px 0;">
              <div style="font-size:15px;font-weight:700;color:#6d28d9;margin-bottom:16px;">👤 Your Washer</div>
              <div style="text-align:center;padding:16px;">
                <div style="width:64px;height:64px;background:linear-gradient(135deg,#7c3aed,#4f46e5);border-radius:50%;margin:0 auto 12px;display:flex;align-items:center;justify-content:center;font-size:28px;">🧑‍🔧</div>
                <div style="font-size:20px;font-weight:700;color:#1e293b;">{washer.FirstName} {washer.LastName}</div>
                <div style="color:#64748b;font-size:14px;margin-top:4px;">⭐ ⭐ ⭐ ⭐ ⭐ &nbsp; Verified Professional</div>
              </div>
              {InfoTable(Row("🔖 Booking ID", $"#{bookingId}"))}
            </div>

            <div style="background:#fffbeb;border:1px dashed #f59e0b;border-radius:12px;padding:20px;margin:20px 0;">
              <div style="font-size:14px;color:#92400e;line-height:1.8;">
                💡 <strong>Tips before your washer arrives:</strong><br/>
                🔑 &nbsp; Make sure your car is accessible<br/>
                🚿 &nbsp; No need for a water source — we bring everything!<br/>
                📱 &nbsp; You'll receive another notification when the wash starts
              </div>
            </div>
            """);

        await SendAsync(customer.Email!, $"🧑‍🔧 Washer Assigned — Booking #{bookingId}", body);
    }

    // ── WASH STARTED ──────────────────────────────────────────────────
    public async Task SendWashStartedAsync(ApplicationUser customer, int bookingId)
    {
        var body = Layout("#0891b2", "🚿", "Your Car Wash Has Begun!", $"""
            <p style="color:#1e293b;font-size:16px;line-height:1.7;margin:0 0 20px;">
              Hi <strong>{customer.FirstName}</strong>! 🧼✨<br/>
              Your car is being pampered right now. Our eco-professional has started the wash!
            </p>

            <div style="background:#ecfeff;border-radius:12px;padding:24px;margin:20px 0;text-align:center;">
              <div style="font-size:48px;margin-bottom:12px;">🚗💧</div>
              <div style="color:#0e7490;font-size:16px;font-weight:600;">Wash in Progress</div>
              {InfoTable(
                Row("🔖 Booking ID", $"#{bookingId}") +
                Row("⏰ Started At", $"{DateTime.Now:hh:mm tt}") +
                Row("📊 Status", Badge("In Progress", "#0891b2"))
              )}
            </div>

            <div style="background:#f0fdf4;border-radius:12px;padding:20px;margin:20px 0;">
              <div style="font-size:14px;color:#166534;line-height:1.8;text-align:center;">
                ♻️ Did you know? Every GreenCarWash session saves<br/>
                <strong style="font-size:18px;color:#15803d;">up to 150 litres of water 💧</strong><br/>
                compared to a traditional hose wash!
              </div>
            </div>

            <p style="color:#94a3b8;font-size:13px;text-align:center;">
              You'll receive a completion notification once your car is sparkling clean ✨
            </p>
            """);

        await SendAsync(customer.Email!, $"🚿 Your Wash Has Started — Booking #{bookingId}", body);
    }

    // ── PAYMENT RECEIPT ───────────────────────────────────────────────
    public async Task SendReceiptAsync(Payment payment, ApplicationUser customer)
    {
        var body = Layout("#059669", "🧾", "Payment Successful!", $"""
            <p style="color:#1e293b;font-size:16px;line-height:1.7;margin:0 0 20px;">
              Hi <strong>{customer.FirstName}</strong>! 💳✅<br/>
              Your payment has been processed successfully. Here's your receipt.
            </p>

            <div style="background:#f0fdf4;border-radius:12px;padding:24px;margin:20px 0;">
              <div style="font-size:15px;font-weight:700;color:#166534;margin-bottom:16px;">💰 Payment Details</div>
              {InfoTable(
                Row("🔖 Booking ID", $"#{payment.BookingId}") +
                Row("🔐 Transaction ID", payment.MockTransactionId ?? "N/A") +
                Row("💵 Amount Paid", $"₹{payment.Amount:F2}") +
                Row("🏦 Gateway", payment.SimulatedGateway ?? "MockPay") +
                Row("📅 Date", $"{DateTime.Now:dd MMM yyyy, hh:mm tt}") +
                Row("✅ Status", Badge("Paid", "#059669"))
              )}
            </div>

            <div style="background:#fffbeb;border-radius:12px;padding:16px;margin:20px 0;text-align:center;">
              <span style="font-size:13px;color:#92400e;">
                🌿 You just helped save <strong>150 litres of water</strong> with your eco-friendly wash choice. Thank you! 💚
              </span>
            </div>

            {Button("Download Invoice 📄", "https://greencarwash.com/invoices", "#059669")}

            <p style="color:#94a3b8;font-size:12px;text-align:center;">
              Keep this email as your payment confirmation. Refund queries:
              <a href="mailto:billing@greencarwash.com" style="color:#059669;">billing@greencarwash.com</a>
            </p>
            """);

        await SendAsync(customer.Email!, $"🧾 Payment Receipt — Booking #{payment.BookingId}", body);
    }

    // ── PAYMENT FAILED ────────────────────────────────────────────────
    public async Task SendPaymentFailedAsync(ApplicationUser customer, int bookingId)
    {
        var body = Layout("#dc2626", "⚠️", "Payment Unsuccessful", $"""
            <p style="color:#1e293b;font-size:16px;line-height:1.7;margin:0 0 20px;">
              Hi <strong>{customer.FirstName}</strong>,<br/>
              Unfortunately, your payment for booking <strong>#{bookingId}</strong> could not be processed. Don't worry — your booking is still saved!
            </p>

            <div style="background:#fef2f2;border:1px solid #fecaca;border-radius:12px;padding:24px;margin:20px 0;text-align:center;">
              <div style="font-size:40px;margin-bottom:12px;">💳❌</div>
              <div style="color:#991b1b;font-size:16px;font-weight:600;">Payment Failed</div>
              {InfoTable(Row("🔖 Booking ID", $"#{bookingId}") + Row("📊 Status", Badge("Payment Failed", "#dc2626")))}
            </div>

            <div style="background:#fff7ed;border-radius:12px;padding:20px;margin:20px 0;">
              <div style="font-size:14px;color:#9a3412;line-height:1.8;">
                💡 <strong>Common reasons for failure:</strong><br/>
                💳 &nbsp; Insufficient balance<br/>
                🔒 &nbsp; Card declined by bank<br/>
                ⏱️ &nbsp; Session timed out<br/>
                📶 &nbsp; Network connectivity issue
              </div>
            </div>

            {Button("Retry Payment 🔄", "https://greencarwash.com/payments/retry", "#dc2626")}

            <p style="color:#94a3b8;font-size:13px;text-align:center;">
              Still having trouble? Contact us at <a href="mailto:support@greencarwash.com" style="color:#dc2626;">support@greencarwash.com</a>
            </p>
            """);

        await SendAsync(customer.Email!, $"⚠️ Payment Failed — Booking #{bookingId}", body);
    }

    // ── SCHEDULED REMINDER (to washer) ───────────────────────────────
    public async Task SendScheduledReminderAsync(ApplicationUser washer, Booking booking)
    {
        var body = Layout("#d97706", "⏰", "Upcoming Wash Reminder", $"""
            <p style="color:#1e293b;font-size:16px;line-height:1.7;margin:0 0 20px;">
              Hi <strong>{washer.FirstName}</strong>! 🧑‍🔧<br/>
              You have an upcoming wash appointment in <strong>2 hours</strong>. Please prepare accordingly.
            </p>

            <div style="background:#fffbeb;border-radius:12px;padding:24px;margin:20px 0;">
              <div style="font-size:15px;font-weight:700;color:#b45309;margin-bottom:16px;">📋 Appointment Details</div>
              {InfoTable(
                Row("🔖 Booking ID", $"#{booking.BookingId}") +
                Row("⏰ Scheduled At", $"{booking.ScheduledAt:dd MMM yyyy, hh:mm tt}") +
                Row("📍 Address", booking.ServiceAddress ?? "See app for details")
              )}
            </div>

            <div style="background:#f0fdf4;border-radius:12px;padding:20px;margin:20px 0;">
              <div style="font-size:14px;color:#166534;line-height:1.8;">
                ✅ <strong>Pre-wash checklist:</strong><br/>
                🧴 &nbsp; Check your eco-wash supplies<br/>
                🚗 &nbsp; Review the vehicle details in the app<br/>
                📱 &nbsp; Ensure the GreenCarWash app is open<br/>
                ⏱️ &nbsp; Aim to arrive 5 minutes early
              </div>
            </div>

            {Button("Open App 📱", "https://greencarwash.com/washer/dashboard", "#d97706")}
            """);

        await SendAsync(washer.Email!, $"⏰ Reminder: Wash in 2 Hours — Booking #{booking.BookingId}", body);
    }

    // ── REVIEW RECEIVED (to washer) ───────────────────────────────────
    public async Task SendReviewReceivedAsync(ApplicationUser washer, byte rating)
    {
        var stars = string.Concat(Enumerable.Repeat("⭐", rating));
        var message = rating >= 4 ? "Amazing work! Keep it up! 🚀" : "Thanks for the feedback — keep improving! 💪";
        var accent = rating >= 4 ? "#f59e0b" : "#6366f1";

        var body = Layout(accent, "⭐", "You Got a New Review!", $"""
            <p style="color:#1e293b;font-size:16px;line-height:1.7;margin:0 0 20px;">
              Hi <strong>{washer.FirstName}</strong>!<br/>
              A customer just left you a review. {message}
            </p>

            <div style="background:#fffbeb;border-radius:12px;padding:32px;margin:20px 0;text-align:center;">
              <div style="font-size:42px;margin-bottom:8px;">{stars}</div>
              <div style="font-size:28px;font-weight:700;color:#1e293b;">{rating} / 5 Stars</div>
              <div style="color:#64748b;font-size:14px;margin-top:8px;">Customer Rating</div>
            </div>

            <div style="background:#f0fdf4;border-radius:12px;padding:20px;margin:20px 0;text-align:center;">
              <div style="font-size:14px;color:#166534;line-height:1.8;">
                🏆 &nbsp; High ratings = more bookings assigned to you!<br/>
                💰 &nbsp; Top-rated washers earn <strong>30% more</strong> in monthly bonuses.<br/>
                🌟 &nbsp; Aim for 5 stars every time!
              </div>
            </div>

            {Button("View My Reviews 📊", "https://greencarwash.com/washer/reviews", accent)}
            """);

        await SendAsync(washer.Email!, $"⭐ New Review Received — {rating}/5 Stars", body);
    }

    // ── ORDER INVOICE ─────────────────────────────────────────────────
    public async Task SendOrderInvoiceAsync(string toEmail, string customerName, int bookingId, decimal amount)
    {
        var body = Layout("#0f172a", "📄", "Your Invoice is Ready", $"""
            <p style="color:#1e293b;font-size:16px;line-height:1.7;margin:0 0 20px;">
              Hi <strong>{customerName}</strong>! 📬<br/>
              Your official invoice for booking <strong>#{bookingId}</strong> is ready.
            </p>

            <div style="background:#f8fafc;border:2px dashed #e2e8f0;border-radius:12px;padding:32px;margin:20px 0;">
              <div style="text-align:center;margin-bottom:20px;">
                <div style="font-size:15px;font-weight:700;color:#64748b;letter-spacing:2px;text-transform:uppercase;">Invoice</div>
                <div style="font-size:36px;font-weight:700;color:#1e293b;margin-top:8px;">₹{amount:F2}</div>
                <div style="color:#64748b;font-size:13px;">Total Amount Due</div>
              </div>
              {InfoTable(
                Row("🔖 Booking ID", $"#{bookingId}") +
                Row("👤 Customer", customerName) +
                Row("📅 Date", $"{DateTime.Now:dd MMM yyyy}") +
                Row("✅ Status", Badge("Paid", "#059669"))
              )}
            </div>

            {Button("Download PDF Invoice 📥", $"https://greencarwash.com/invoices/{bookingId}", "#0f172a")}

            <p style="color:#94a3b8;font-size:12px;text-align:center;">
              This is an auto-generated invoice. For queries:
              <a href="mailto:billing@greencarwash.com" style="color:#1abc9c;">billing@greencarwash.com</a>
            </p>
            """);

        await SendAsync(toEmail, $"📄 Invoice for Booking #{bookingId} — ₹{amount:F2}", body);
    }

    // ── BOOKING DECLINED ──────────────────────────────────────────────
    public async Task SendBookingDeclinedAsync(ApplicationUser customer, int bookingId, string reason)
    {
        var body = Layout("#dc2626", "❌", "Booking Could Not Be Accepted", $"""
            <p style="color:#1e293b;font-size:16px;line-height:1.7;margin:0 0 20px;">
            Hi <strong>{customer.FirstName}</strong>,<br/>
            Unfortunately, your booking <strong>#{bookingId}</strong> was declined by the assigned washer.
            Don't worry — we'll find you another washer right away!
            </p>

            <div style="background:#fef2f2;border:1px solid #fecaca;border-radius:12px;padding:24px;margin:20px 0;">
            <div style="font-size:15px;font-weight:700;color:#991b1b;margin-bottom:16px;">📋 Decline Details</div>
            {InfoTable(
                Row("🔖 Booking ID", $"#{bookingId}") +
                Row("❌ Reason",     reason) +
                Row("📊 Status",     Badge("Declined", "#dc2626"))
            )}
            </div>

            <div style="background:#eff6ff;border-radius:12px;padding:20px;margin:20px 0;">
            <div style="font-size:14px;color:#1d4ed8;line-height:1.8;text-align:center;">
                🔄 <strong>What happens next?</strong><br/>
                Our system is automatically searching for an available washer.<br/>
                You will receive a new confirmation shortly. No action needed!
            </div>
            </div>

            {Button("View Booking Status 📱", "https://greencarwash.com/bookings", "#dc2626")}
            """);

        await SendAsync(customer.Email!, $"❌ Booking #{bookingId} Declined — Finding Another Washer", body);
    }

    // ── WASH COMPLETED ────────────────────────────────────────────────
    public async Task SendWashCompletedAsync(ApplicationUser customer, int bookingId, string? photoUrl)
    {
        var photoSection = string.IsNullOrEmpty(photoUrl) ? "" : $"""
            <div style="text-align:center;margin:20px 0;">
            <img src="{photoUrl}" alt="After Wash Photo"
                style="max-width:100%;border-radius:12px;border:2px solid #bbf7d0;" />
            <div style="color:#64748b;font-size:12px;margin-top:8px;">📸 After-wash photo from your washer</div>
            </div>
            """;

        var body = Layout("#059669", "🏆", "Your Car Is Sparkling Clean!", $"""
            <p style="color:#1e293b;font-size:16px;line-height:1.7;margin:0 0 20px;">
            Hi <strong>{customer.FirstName}</strong>! 🎉<br/>
            Your car wash has been completed successfully. Time to show off that shine!
            </p>

            <div style="background:#f0fdf4;border-radius:12px;padding:24px;margin:20px 0;text-align:center;">
            <div style="font-size:56px;margin-bottom:8px;">🚗✨</div>
            <div style="color:#166534;font-size:18px;font-weight:700;">Wash Complete!</div>
            {InfoTable(
                Row("🔖 Booking ID",   $"#{bookingId}") +
                Row("⏰ Completed At", $"{DateTime.Now:dd MMM yyyy, hh:mm tt}") +
                Row("📊 Status",       Badge("Completed", "#059669"))
            )}
            </div>

            {photoSection}

            <div style="background:#fffbeb;border-radius:12px;padding:20px;margin:20px 0;text-align:center;">
            <div style="font-size:15px;font-weight:700;color:#b45309;margin-bottom:12px;">⭐ How was your experience?</div>
            <div style="font-size:14px;color:#92400e;margin-bottom:16px;">
                Your feedback helps our washers improve and grow. Takes only 10 seconds!
            </div>
            {Button("Leave a Review ⭐", $"https://greencarwash.com/review/{bookingId}", "#f59e0b")}
            </div>

            <div style="background:#ecfeff;border-radius:12px;padding:16px;margin:20px 0;text-align:center;">
            <span style="font-size:13px;color:#0e7490;">
                💧 This wash saved <strong>~150 litres of water</strong>. You made an eco-friendly choice today! 🌿
            </span>
            </div>
            """);

        await SendAsync(customer.Email!, $"✨ Your Car Is Clean! Booking #{bookingId} Complete", body);
    }

    // ── PAYMENT CONFIRMED ─────────────────────────────────────────────
    public async Task SendPaymentConfirmedAsync(ApplicationUser customer, int bookingId, decimal amount)
    {
        var body = Layout("#059669", "💚", "Payment Confirmed!", $"""
            <p style="color:#1e293b;font-size:16px;line-height:1.7;margin:0 0 20px;">
            Hi <strong>{customer.FirstName}</strong>! ✅<br/>
            We've successfully received your payment. Your booking is now confirmed and active.
            </p>

            <div style="background:#f0fdf4;border:2px solid #bbf7d0;border-radius:12px;padding:32px;margin:20px 0;text-align:center;">
            <div style="font-size:48px;margin-bottom:8px;">💳✅</div>
            <div style="font-size:32px;font-weight:700;color:#166534;">₹{amount:F2}</div>
            <div style="color:#4ade80;font-size:14px;margin-top:4px;font-weight:600;">Payment Successful</div>
            {InfoTable(
                Row("🔖 Booking ID", $"#{bookingId}") +
                Row("💰 Amount",     $"₹{amount:F2}") +
                Row("📅 Date",       $"{DateTime.Now:dd MMM yyyy, hh:mm tt}") +
                Row("✅ Status",     Badge("Confirmed", "#059669"))
            )}
            </div>

            <div style="background:#fffbeb;border-radius:12px;padding:16px;margin:20px 0;text-align:center;">
            <span style="font-size:13px;color:#92400e;">
                🔐 Your payment is <strong>100% secure</strong>. A detailed receipt has been sent separately.
            </span>
            </div>

            {Button("View My Booking 📋", "https://greencarwash.com/bookings", "#059669")}
            """);

        await SendAsync(customer.Email!, $"💚 Payment Confirmed — ₹{amount:F2} for Booking #{bookingId}", body);
    }

    // ── BOOKING CANCELLED ─────────────────────────────────────────────
    public async Task SendBookingCancelledAsync(ApplicationUser customer, int bookingId, string cancelledBy)
    {
        var byAdmin = cancelledBy == "Admin";
        var accent  = byAdmin ? "#7c3aed" : "#64748b";

        var body = Layout(accent, "🚫", "Booking Cancelled", $"""
            <p style="color:#1e293b;font-size:16px;line-height:1.7;margin:0 0 20px;">
            Hi <strong>{customer.FirstName}</strong>,<br/>
            Your booking <strong>#{bookingId}</strong> has been cancelled
            {(byAdmin ? "by our admin team" : "as requested")}.
            </p>

            <div style="background:#f8fafc;border-radius:12px;padding:24px;margin:20px 0;">
            {InfoTable(
                Row("🔖 Booking ID",   $"#{bookingId}") +
                Row("🚫 Cancelled By", cancelledBy) +
                Row("📅 Date",         $"{DateTime.Now:dd MMM yyyy, hh:mm tt}") +
                Row("📊 Status",       Badge("Cancelled", "#64748b"))
            )}
            </div>

            <div style="background:#eff6ff;border-radius:12px;padding:20px;margin:20px 0;">
            <div style="font-size:14px;color:#1d4ed8;line-height:1.8;text-align:center;">
                💰 <strong>Refund Policy:</strong><br/>
                Cancellations made <strong>2+ hours before</strong> the appointment receive a full refund.<br/>
                Refunds are processed within <strong>3–5 business days</strong>.
            </div>
            </div>

            {Button("Book Again 🚗", "https://greencarwash.com/book", accent)}

            <p style="color:#94a3b8;font-size:13px;text-align:center;">
            Questions about your cancellation? Contact <a href="mailto:support@greencarwash.com" style="color:{accent};">support@greencarwash.com</a>
            </p>
            """);

        await SendAsync(customer.Email!, $"🚫 Booking #{bookingId} Has Been Cancelled", body);
    }

    // ── NEW WASH REQUEST (to washer) ──────────────────────────────────
    public async Task SendNewWashRequestAsync(ApplicationUser washer, BookingResponseDto booking)
    {
        var body = Layout("#f59e0b", "🔔", "New Wash Request!", $"""
            <p style="color:#1e293b;font-size:16px;line-height:1.7;margin:0 0 20px;">
            Hi <strong>{washer.FirstName}</strong>! 🧑‍🔧<br/>
            You have a new wash request waiting for your confirmation. Act fast — requests expire in <strong>10 minutes</strong>!
            </p>

            <div style="background:#fffbeb;border:2px solid #fde68a;border-radius:12px;padding:24px;margin:20px 0;">
            <div style="font-size:15px;font-weight:700;color:#b45309;margin-bottom:16px;">📋 Request Details</div>
            {InfoTable(
                Row("🔖 Booking ID",  $"#{booking.BookingId}") +
                Row("🧽 Service",      booking.ServicePlanName) +
                Row("📍 Address",      booking.ServiceAddress) +
                Row("💰 Earnings",     $"₹{booking.FinalAmount:F2}") +
                Row("📅 Scheduled",    booking.ScheduledAt?.ToString("dd MMM yyyy, hh:mm tt") ?? "ASAP — Wash Now")
            )}
            </div>

            <div style="background:#f0fdf4;border-radius:12px;padding:16px;margin:20px 0;text-align:center;">
            <span style="font-size:13px;color:#166534;">
                ⏱️ <strong>Respond within 10 minutes</strong> to secure this booking. <br/>
                Unaccepted requests are auto-reassigned.
            </span>
            </div>

            <table width="100%" cellpadding="0" cellspacing="0" style="margin:20px 0;">
            <tr>
                <td width="48%" style="text-align:right;padding-right:8px;">
                <a href="https://greencarwash.com/washer/accept/{booking.BookingId}"
                    style="background:#059669;color:#fff;text-decoration:none;padding:14px 28px;
                            border-radius:50px;font-size:14px;font-weight:700;display:inline-block;">
                    ✅ Accept
                </a>
                </td>
                <td width="48%" style="text-align:left;padding-left:8px;">
                <a href="https://greencarwash.com/washer/decline/{booking.BookingId}"
                    style="background:#dc2626;color:#fff;text-decoration:none;padding:14px 28px;
                            border-radius:50px;font-size:14px;font-weight:700;display:inline-block;">
                    ❌ Decline
                </a>
                </td>
            </tr>
            </table>
            """);

        await SendAsync(washer.Email!, $"🔔 New Wash Request — Booking #{booking.BookingId} | ₹{booking.FinalAmount:F2}", body);
    }

    // ── PASSWORD RESET ────────────────────────────────────────────────
    public async Task SendPasswordResetAsync(ApplicationUser user, string resetLink)
    {
        var body = Layout("#7c3aed", "🔐", "Reset Your Password", $"""
            <p style="color:#1e293b;font-size:16px;line-height:1.7;margin:0 0 20px;">
            Hi <strong>{user.FirstName}</strong>,<br/>
            We received a request to reset your GreenCarWash password. Click the button below to create a new one.
            </p>

            <div style="background:#f5f3ff;border:1px solid #ddd6fe;border-radius:12px;padding:24px;margin:20px 0;text-align:center;">
            <div style="font-size:40px;margin-bottom:12px;">🔑</div>
            <div style="color:#6d28d9;font-size:15px;font-weight:600;margin-bottom:8px;">Password Reset Requested</div>
            <div style="color:#64748b;font-size:13px;">This link expires in <strong>15 minutes</strong></div>
            </div>

            {Button("Reset My Password 🔐", resetLink, "#7c3aed")}

            <div style="background:#fef2f2;border-radius:12px;padding:16px;margin:20px 0;text-align:center;">
            <span style="font-size:13px;color:#991b1b;">
                🚨 <strong>Didn't request this?</strong> Ignore this email — your password won't change.<br/>
                If you're concerned, contact us immediately at
                <a href="mailto:security@greencarwash.com" style="color:#dc2626;">security@greencarwash.com</a>
            </span>
            </div>

            <p style="color:#94a3b8;font-size:12px;text-align:center;">
            For security, this link expires in 15 minutes and can only be used once.
            </p>
            """);

        await SendAsync(user.Email!, "🔐 Reset Your GreenCarWash Password", body);
    }

    // ── PAYMENT LINK ──────────────────────────────────────────────────
    public async Task SendPaymentLinkAsync(ApplicationUser customer, int bookingId, string paymentLinkUrl, decimal amount)
    {
        var body = Layout("#059669", "💳", "Payment Link for Your Booking", $"""
            <p style="color:#1e293b;font-size:16px;line-height:1.7;margin:0 0 20px;">
              Hi <strong>{customer.FirstName}</strong>! 💚<br/>
              A washer has accepted your booking. Please complete the payment to confirm your appointment.
            </p>

            <div style="background:#f0fdf4;border-radius:12px;padding:24px;margin:20px 0;">
              <div style="font-size:15px;font-weight:700;color:#166534;margin-bottom:16px;">📋 Booking Summary</div>
              {InfoTable(
                Row("🔖 Booking ID", $"#{bookingId}") +
                Row("💰 Amount Due", $"₹{amount:F2}") +
                Row("📊 Status", Badge("Awaiting Payment", "#f59e0b"))
              )}
            </div>

            <div style="background:#fffbeb;border:1px dashed #f59e0b;border-radius:12px;padding:20px;margin:20px 0;text-align:center;">
              <div style="font-size:36px;margin-bottom:8px;">🔐</div>
              <div style="color:#92400e;font-size:14px;line-height:1.8;">
                Your payment is processed through <strong>Razorpay</strong> — a secure and trusted payment gateway.<br/>
                We accept <strong>UPI, Cards, NetBanking, and Wallets</strong>.
              </div>
            </div>

            {Button("Pay Now 💳", paymentLinkUrl, "#059669")}

            <p style="color:#94a3b8;font-size:13px;text-align:center;margin-top:16px;">
              ⏱️ This payment link expires in <strong>48 hours</strong>.<br/>
              Once paid, your washer will be notified and service will begin shortly.
            </p>

            <div style="background:#f0fdf4;border-radius:12px;padding:16px;margin:20px 0;text-align:center;">
              <span style="font-size:13px;color:#166534;">
                🌿 <strong>Eco Tip:</strong> This wash saves up to <strong>150 litres</strong> of water! Thank you for choosing green. 💚
              </span>
            </div>
            """);

        await SendAsync(customer.Email!, $"💳 Payment Link — Booking #{bookingId} | ₹{amount:F2}", body);
    }

    // ── ACCOUNT DEACTIVATED (by admin) ───────────────────────────────
    public async Task SendAccountDeactivatedAsync(ApplicationUser user, string reason)
    {
        var body = Layout("#dc2626", "⛔", "Account Deactivated", $"""
            <p style="color:#1e293b;font-size:16px;line-height:1.7;margin:0 0 20px;">
            Hi <strong>{user.FirstName}</strong>,<br/>
            Your GreenCarWash account has been <strong>temporarily deactivated</strong> by our admin team.
            </p>

            <div style="background:#fef2f2;border:1px solid #fecaca;border-radius:12px;padding:24px;margin:20px 0;">
            {InfoTable(
                Row("👤 Account",       user.Email!) +
                Row("📅 Date",          $"{DateTime.Now:dd MMM yyyy, hh:mm tt}") +
                Row("📝 Reason",        reason) +
                Row("📊 Status",        Badge("Deactivated", "#dc2626"))
            )}
            </div>

            <div style="background:#fffbeb;border-radius:12px;padding:20px;margin:20px 0;">
            <div style="font-size:14px;color:#92400e;line-height:1.8;text-align:center;">
                💬 <strong>Think this is a mistake?</strong><br/>
                Contact our support team to appeal this decision.<br/>
                Most accounts are reviewed within <strong>24–48 hours</strong>.
            </div>
            </div>

            {Button("Contact Support 📧", "mailto:support@greencarwash.com", "#dc2626")}
            """);

        await SendAsync(user.Email!, "⛔ Your GreenCarWash Account Has Been Deactivated", body);
    }
}
