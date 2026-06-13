using System.ComponentModel.DataAnnotations;

namespace GreenCarWash.Models.DTOs.Request;

public class MockPaymentRequestDto
{
    [Required]
    public int BookingId { get; set; }

    [Required, Range(0.01, 99999)]
    public decimal Amount { get; set; }

    // Set true in tests to simulate gateway failure — useful for testing error paths
    public bool SimulateFailure { get; set; } = false;
}
