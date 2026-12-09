namespace Domain.Weapons;

public record WeaponSpecifications
{
    public string? Caliber { get; init; }
    public decimal? WeightKg { get; init; }
    public int? BarrelLengthMm { get; init; }
    public string? Manufacturer { get; init; }
    public int? Capacity { get; init; }

    public static WeaponSpecifications Empty() => new();
}
