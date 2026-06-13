using System.ComponentModel.DataAnnotations;

namespace GreenCarWash.Models.DTOs.Request;

public class RefreshTokenRequestDto
{
    [Required]
    public string Token { get; set; } = string.Empty;
}
