using GreenCarWash.Models.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace GreenCarWash.Data;

// IdentityDbContext<ApplicationUser> tells EF Core to create all Identity tables
// (AspNetUsers, AspNetRoles, AspNetUserRoles, AspNetUserClaims, etc.)
public class AppDbContext : IdentityDbContext<ApplicationUser>
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    // One DbSet per entity = one table in SQL Server
    public DbSet<Car> Cars { get; set; }
    public DbSet<ServicePlan> ServicePlans { get; set; }
    public DbSet<AddOn> AddOns { get; set; }
    public DbSet<Booking> Bookings { get; set; }
    public DbSet<BookingAddOn> BookingAddOns { get; set; }
    public DbSet<PromoCode> PromoCodes { get; set; }
    public DbSet<Payment> Payments { get; set; }
    public DbSet<Review> Reviews { get; set; }
    public DbSet<Notification> Notifications { get; set; }
    public DbSet<Order> Orders { get; set; }

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);

        // Fix all cascade cycles for SQL Server
        foreach (var relationship in builder.Model.GetEntityTypes()
            .SelectMany(e => e.GetForeignKeys()))
        {
            relationship.DeleteBehavior = DeleteBehavior.NoAction;
        }
    }
}
