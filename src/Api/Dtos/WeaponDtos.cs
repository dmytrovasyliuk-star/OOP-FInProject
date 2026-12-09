using Domain.Weapons;

namespace Api.Dtos;

public record WeaponSpecificationsDto(
    string? Caliber,
    decimal? WeightKg,
    int? BarrelLengthMm,
    string? Manufacturer,
    int? Capacity)
{
    public WeaponSpecifications ToDomainModel() => new()
    {
        Caliber = Caliber,
        WeightKg = WeightKg,
        BarrelLengthMm = BarrelLengthMm,
        Manufacturer = Manufacturer,
        Capacity = Capacity
    };

    public static WeaponSpecificationsDto FromDomainModel(WeaponSpecifications specs)
        => new(specs.Caliber, specs.WeightKg, specs.BarrelLengthMm, specs.Manufacturer, specs.Capacity);
}

public record CreateWeaponDto(
    string Title,
    string Description,
    IReadOnlyList<Guid> CategoryIds,
    WeaponSpecificationsDto? Specifications);

public record UpdateWeaponDto(
    Guid Id,
    string Title,
    string Description,
    IReadOnlyList<Guid> CategoryIds,
    WeaponSpecificationsDto? Specifications);

public record WeaponCategoryDto(Guid Id, string Name);

public record WeaponImageDto(Guid Id, string OriginalName)
{
    public static WeaponImageDto FromDomainModel(WeaponImage image)
        => new(image.Id.Value, image.OriginalName);
}

public record WeaponDto(
    Guid Id,
    string Title,
    string Description,
    DateTime CreatedAt,
    DateTime? UpdatedAt,
    WeaponSpecificationsDto Specifications,
    IReadOnlyList<WeaponCategoryDto> Categories,
    IReadOnlyList<WeaponImageDto> Images)
{
    public static WeaponDto FromDomainModel(Weapon weapon)
        => new(
            weapon.Id.Value,
            weapon.Title,
            weapon.Description,
            weapon.CreatedAt,
            weapon.UpdatedAt,
            WeaponSpecificationsDto.FromDomainModel(weapon.Specifications),
            weapon.Categories
                .Where(wc => wc.Category is not null)
                .Select(wc => new WeaponCategoryDto(wc.CategoryId.Value, wc.Category!.Name))
                .ToList(),
            weapon.Images
                .Select(WeaponImageDto.FromDomainModel)
                .ToList());
}
