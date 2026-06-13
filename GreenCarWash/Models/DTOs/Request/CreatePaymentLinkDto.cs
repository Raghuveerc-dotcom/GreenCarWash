using System.ComponentModel.DataAnnotations;

namespace GreenCarWash.Models.DTOs.Request;

public class CreatePaymentLinkDto
{
    [Required]
    public int BookingId { get; set; }
}
