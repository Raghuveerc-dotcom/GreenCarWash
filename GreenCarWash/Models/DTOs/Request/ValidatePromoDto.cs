using System.ComponentModel.DataAnnotations;

namespace GreenCarWash.Models.DTOs.Request;

public class ValidatePromoDto
{
    [Required] public string Code { get; set; } = string.Empty;
    [Required] public decimal BookingTotal { get; set; }
}
