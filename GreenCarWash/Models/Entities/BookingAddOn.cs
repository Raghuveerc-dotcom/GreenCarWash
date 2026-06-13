namespace GreenCarWash.Models.Entities;

// Junction table — resolves Booking <-> AddOn many-to-many relationship
// Primary key is COMPOSITE: (BookingId, AddOnId) — configured in Fluent API
public class BookingAddOn
{
    public int BookingId { get; set; }
    public int AddOnId { get; set; }

    // Navigation
    public Booking Booking { get; set; } = null!;
    public AddOn AddOn { get; set; } = null!;
}
