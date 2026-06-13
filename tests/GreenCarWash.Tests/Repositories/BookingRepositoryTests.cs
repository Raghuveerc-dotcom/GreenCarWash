using GreenCarWash.Models.Entities;
using GreenCarWash.Models.Enums;
using GreenCarWash.Data;
using GreenCarWash.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using NUnit.Framework;

namespace GreenCarWash.Tests.Repositories;

[TestFixture]
public class BookingRepositoryTests
{
    private AppDbContext      _ctx;
    private BookingRepository _repo;

    [SetUp]
    public void SetUp()
    {
        var opts = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            // ── KEY FIX: suppress warnings that cause silent query failures ──
            .ConfigureWarnings(w =>
                w.Ignore(InMemoryEventId.TransactionIgnoredWarning))
            .Options;

        _ctx  = new AppDbContext(opts);
        _repo = new BookingRepository(_ctx);
    }

    [TearDown]
    public void TearDown() => _ctx.Dispose();

    // ── TEST 1: GetByCustomerIdAsync filters correctly ─────────────────
    [Test]
    public async Task GetByCustomerIdAsync_ReturnsOnlyThatCustomersBookings()
    {
        // Seed directly to DbContext — bypasses repo to isolate the query test
        await _ctx.Bookings.AddRangeAsync(
            new Booking
            {
                CustomerId     = "custA",
                Status         = BookingStatus.Pending,
                ServiceAddress = "A",
                ServicePlanId  = 1,
                CarId          = 1,
                TotalAmount    = 100m,
                FinalAmount    = 100m
            },
            new Booking
            {
                CustomerId     = "custA",
                Status         = BookingStatus.Completed,
                ServiceAddress = "B",
                ServicePlanId  = 1,
                CarId          = 1,
                TotalAmount    = 200m,
                FinalAmount    = 200m
            },
            new Booking
            {
                CustomerId     = "custB",
                Status         = BookingStatus.Pending,
                ServiceAddress = "C",
                ServicePlanId  = 1,
                CarId          = 1,
                TotalAmount    = 150m,
                FinalAmount    = 150m
            }
        );
        await _ctx.SaveChangesAsync();

        var results = await _repo.GetByCustomerIdAsync("custA");

        Assert.That(results.Count,                        Is.EqualTo(2));
        Assert.That(results.All(b => b.CustomerId == "custA"), Is.True);
    }

    // ── TEST 2: GetByStatusAsync filters by status ─────────────────────
    [Test]
    public async Task GetByStatusAsync_ReturnsPendingOnly()
    {
        await _ctx.Bookings.AddRangeAsync(
            new Booking
            {
                CustomerId     = "c1",
                Status         = BookingStatus.Pending,
                ServiceAddress = "A",
                ServicePlanId  = 1,
                CarId          = 1,
                TotalAmount    = 100m,
                FinalAmount    = 100m
            },
            new Booking
            {
                CustomerId     = "c1",
                Status         = BookingStatus.Accepted,
                ServiceAddress = "B",
                ServicePlanId  = 1,
                CarId          = 1,
                TotalAmount    = 100m,
                FinalAmount    = 100m
            },
            new Booking
            {
                CustomerId     = "c2",
                Status         = BookingStatus.Pending,
                ServiceAddress = "C",
                ServicePlanId  = 1,
                CarId          = 1,
                TotalAmount    = 100m,
                FinalAmount    = 100m
            }
        );
        await _ctx.SaveChangesAsync();

        var results = await _repo.GetByStatusAsync(BookingStatus.Pending);

        Assert.That(results.Count,                              Is.EqualTo(2));
        Assert.That(results.All(b => b.Status == BookingStatus.Pending), Is.True);
    }

    // ── TEST 3: AddAsync saves and returns with generated ID ───────────
    [Test]
    public async Task AddAsync_ValidBooking_SavesAndReturnsWithId()
    {
        var booking = new Booking
        {
            CustomerId     = "cust1",
            Status         = BookingStatus.Pending,
            ServiceAddress = "10 Test St",
            ServicePlanId  = 1,
            CarId          = 1,
            TotalAmount    = 299m,
            FinalAmount    = 299m
        };

        var saved = await _repo.AddAsync(booking);

        Assert.That(saved.BookingId, Is.GreaterThan(0));
        Assert.That(_ctx.Bookings.Count(), Is.EqualTo(1));
    }

    // ── TEST 4: UpdateAsync persists changes ───────────────────────────
    [Test]
    public async Task UpdateAsync_ChangesStatus_PersistsToDb()
    {
        var booking = new Booking
        {
            CustomerId     = "cust1",
            Status         = BookingStatus.Pending,
            ServiceAddress = "10 Test St",
            ServicePlanId  = 1,
            CarId          = 1,
            TotalAmount    = 100m,
            FinalAmount    = 100m
        };
        await _ctx.Bookings.AddAsync(booking);
        await _ctx.SaveChangesAsync();

        booking.Status = BookingStatus.Accepted;
        await _repo.UpdateAsync(booking);

        var updated = await _ctx.Bookings.FindAsync(booking.BookingId);
        Assert.That(updated!.Status, Is.EqualTo(BookingStatus.Accepted));
    }

    // ── TEST 5: GetByCustomerIdAsync returns empty for unknown user ─────
    [Test]
    public async Task GetByCustomerIdAsync_UnknownCustomer_ReturnsEmpty()
    {
        await _ctx.Bookings.AddAsync(new Booking
        {
            CustomerId     = "custA",
            Status         = BookingStatus.Pending,
            ServiceAddress = "A",
            ServicePlanId  = 1,
            CarId          = 1,
            TotalAmount    = 100m,
            FinalAmount    = 100m
        });
        await _ctx.SaveChangesAsync();

        var results = await _repo.GetByCustomerIdAsync("nobody");

        Assert.That(results.Count, Is.EqualTo(0));
    }
}