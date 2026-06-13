using GreenCarWash.Services.Interfaces;
using GreenCarWash.Services;
using GreenCarWash.Repositories.Interfaces;
using GreenCarWash.Repositories;
using GreenCarWash.Utilities;

namespace GreenCarWash.Extensions;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddApplicationServices(
        this IServiceCollection services, IConfiguration configuration)
    {
        // ─── REPOSITORIES ───────────────────────────────────────────
        services.AddScoped<IBookingRepository, BookingRepository>();
        services.AddScoped<ICarRepository, CarRepository>();
        services.AddScoped<IServicePlanRepository, ServicePlanRepository>();
        services.AddScoped<IAddOnRepository, AddOnRepository>();
        services.AddScoped<IPaymentRepository, PaymentRepository>();
        services.AddScoped<IReviewRepository, ReviewRepository>();
        services.AddScoped<IPromoCodeRepository, PromoCodeRepository>();
        services.AddScoped<IOrderRepository, OrderRepository>();
        services.AddScoped<INotificationRepository, NotificationRepository>();
        services.AddScoped<ICustomerRepository, CustomerRepository>();
        services.AddScoped<IWasherRepository, WasherRepository>();
        services.AddScoped<IReportRepository, ReportRepository>();

        // ─── APPLICATION SERVICES ───────────────────────────────────
        services.AddScoped<IAuthService, AuthService>();
        services.AddScoped<IBookingService, BookingService>();
        services.AddScoped<IWasherService, WasherService>();
        services.AddScoped<ICustomerService, CustomerService>();
        services.AddScoped<INotificationService, NotificationService>();
        services.AddScoped<IReviewService, ReviewService>();
        services.AddScoped<IAdminService, AdminService>();
        services.AddScoped<IOrderService, OrderService>();
        services.AddScoped<IReportService, ReportService>();
        services.AddScoped<IServicePlanService, ServicePlanService>();
        services.AddScoped<IAddOnService, AddOnService>();

        // ─── INFRASTRUCTURE SERVICES ────────────────────────────────
        services.AddScoped<IEmailService, SmtpEmailService>();
        services.AddSingleton<IJwtTokenGenerator, JwtTokenGenerator>();

        // ─── PAYMENT GATEWAY (configurable via appsettings) ──────────
        var provider = configuration.GetValue<string>("PaymentGateway:Provider") ?? "Mock";
        if (provider == "Razorpay")
            services.AddScoped<IPaymentService, RazorpayPaymentService>();
        else
            services.AddScoped<IPaymentService, MockPaymentService>();

        return services;
    }
}
