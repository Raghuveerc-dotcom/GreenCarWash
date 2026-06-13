namespace GreenCarWash.Models.Enums;

public enum BookingType
{
    WashNow,       // Customer wants immediate service — ScheduledAt is null
    ScheduleLater  // Customer picked a future date/time — ScheduledAt has a value
}
