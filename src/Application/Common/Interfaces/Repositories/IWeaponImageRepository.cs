using Domain.Weapons;

namespace Application.Common.Interfaces.Repositories;

public interface IWeaponImageRepository
{
    Task<WeaponImage> AddAsync(WeaponImage image, CancellationToken cancellationToken);
}
