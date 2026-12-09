using Domain.Weapons;
using LanguageExt;

namespace Application.Common.Interfaces.Repositories;

public interface IWeaponRepository
{
    Task<Option<Weapon>> GetByIdAsync(WeaponId id, CancellationToken cancellationToken);
    Task<Option<Weapon>> GetByTitleAsync(string title, CancellationToken cancellationToken);
    Task<Weapon> AddAsync(Weapon weapon, CancellationToken cancellationToken);
    Task<Weapon> UpdateAsync(Weapon weapon, CancellationToken cancellationToken);
    Task<Weapon> DeleteAsync(Weapon weapon, CancellationToken cancellationToken);
}
