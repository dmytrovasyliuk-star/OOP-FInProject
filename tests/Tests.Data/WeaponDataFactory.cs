using Api.Dtos;
using Domain.Categories;
using Domain.Weapons;

namespace Tests.Data;

public static class WeaponDataFactory
{
    public static WeaponSpecificationsDto CreateValidSpecificationsDto(
        string caliber = "5.56x45mm NATO",
        decimal weightKg = 3.4m,
        int barrelLengthMm = 415,
        string manufacturer = "Colt Defense",
        int capacity = 30)
        => new(caliber, weightKg, barrelLengthMm, manufacturer, capacity);

    public static CreateWeaponDto CreateValidCreateDto(
        IReadOnlyList<Guid> categoryIds,
        string? title = null,
        string? description = null,
        WeaponSpecificationsDto? specifications = null)
        => new(
            title ?? $"Weapon-{Guid.NewGuid():N}",
            description ?? "Standard tactical firearm description for integration testing.",
            categoryIds,
            specifications ?? CreateValidSpecificationsDto());

    public static UpdateWeaponDto CreateValidUpdateDto(
        Guid id,
        IReadOnlyList<Guid> categoryIds,
        string? title = null,
        string? description = null,
        WeaponSpecificationsDto? specifications = null)
        => new(
            id,
            title ?? $"UpdatedWeapon-{Guid.NewGuid():N}",
            description ?? "Updated tactical firearm description for integration testing.",
            categoryIds,
            specifications ?? CreateValidSpecificationsDto("7.62x39mm", 3.8m, 415, "Izhmash", 30));

    public static Weapon CreateDomainEntity(
        CategoryId categoryId,
        string? title = null,
        string? description = null,
        WeaponSpecifications? specifications = null)
    {
        var weaponId = WeaponId.New();
        var specs = specifications ?? new WeaponSpecifications
        {
            Caliber = "9x19mm Parabellum",
            WeightKg = 0.71m,
            BarrelLengthMm = 114,
            Manufacturer = "Glock",
            Capacity = 17
        };

        var weapon = Weapon.New(
            weaponId,
            title ?? $"Weapon-{Guid.NewGuid():N}",
            description ?? "Seeded weapon description for integration testing.",
            specs);

        weapon.Categories.Add(WeaponCategory.New(weaponId, categoryId));
        return weapon;
    }
}
