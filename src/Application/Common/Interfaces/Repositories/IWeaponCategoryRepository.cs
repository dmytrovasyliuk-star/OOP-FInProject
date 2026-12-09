using Domain.Weapons;

namespace Application.Common.Interfaces.Repositories;

public interface IWeaponCategoryRepository
{
    Task AddRangeAsync(IEnumerable<WeaponCategory> links, CancellationToken cancellationToken);
    Task RemoveRangeAsync(IEnumerable<WeaponCategory> links, CancellationToken cancellationToken);
}
