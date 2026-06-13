namespace GreenCarWash.Models.Enums;

// WHY enum: enforces a fixed set of valid states.
// Stored as string in DB (e.g. 'Pending') so DB rows are human-readable.
// Transitions: Pending→Accepted→InProcess→Completed OR Pending→Cancelled
public enum BookingStatus
{
    Pending,     // Booking just created — waiting for a washer to accept
    Accepted,    // A washer has accepted the job
    InProcess,   // Washer has started the wash
    Completed,   // Wash done and payment processed
    Cancelled    // Customer cancelled (only allowed from Pending)
}
