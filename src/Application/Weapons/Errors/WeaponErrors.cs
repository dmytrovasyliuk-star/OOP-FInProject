using Domain.Categories;
using Domain.Weapons;

namespace Application.Weapons.Errors;

public abstract record WeaponError
{
    public sealed record AlreadyExists(string Title) : WeaponError;
    public sealed record NotFound(WeaponId Id) : WeaponError;
    public sealed record CategoriesNotFound(IReadOnlyCollection<CategoryId> MissingIds) : WeaponError;
    public sealed record Unhandled(Exception Exception) : WeaponError;
}
