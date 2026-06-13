using System.ComponentModel.DataAnnotations;

namespace GreenCarWash.Models.DTOs.Request;

public class AssignWasherDto
{
    [Required] public string WasherId { get; set; } = string.Empty;
}
