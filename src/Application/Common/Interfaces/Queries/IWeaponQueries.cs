using Domain.Weapons;

namespace Application.Common.Interfaces.Queries;

public interface IWeaponQueries
{
    Task<IReadOnlyList<Weapon>> GetAllAsync(CancellationToken cancellationToken);
}
