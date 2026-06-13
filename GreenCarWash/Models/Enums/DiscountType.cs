namespace GreenCarWash.Models.Enums;

public enum DiscountType
{
    Percentage, // e.g. 10% off — FinalAmount = Total * (1 - value/100)
    Fixed       // e.g. $5 off  — FinalAmount = Total - value
}
