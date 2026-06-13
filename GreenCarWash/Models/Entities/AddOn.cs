using System.ComponentModel.DataAnnotations;

namespace GreenCarWash.Models.Entities;

public class AddOn
{
    public int AddOnId { get; set; }

    [Required, MaxLength(150)]
    public string Name { get; set; } = string.Empty;  // e.g. Interior Vacuum, Wax

    [MaxLength(500)]
    public string? Description { get; set; }

    public decimal Price { get; set; }
    public bool IsActive { get; set; } = true;

    public ICollection<BookingAddOn> BookingAddOns { get; set; } = new List<BookingAddOn>();
}
