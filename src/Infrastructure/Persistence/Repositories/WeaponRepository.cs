using Application.Common.Interfaces.Queries;
using Application.Common.Interfaces.Repositories;
using Domain.Weapons;
using LanguageExt;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Persistence.Repositories;

public class WeaponRepository(ApplicationDbContext context)
    : IWeaponRepository, IWeaponQueries
{
    public async Task<Option<Weapon>> GetByIdAsync(WeaponId id, CancellationToken cancellationToken)
    {
        var entity = await context.Weapons
            .Include(w => w.Categories)
                .ThenInclude(wc => wc.Category)
            .Include(w => w.Images)
            .FirstOrDefaultAsync(w => w.Id == id, cancellationToken);

        return entity is null ? Option<Weapon>.None : Option<Weapon>.Some(entity);
    }

    public async Task<Option<Weapon>> GetByTitleAsync(string title, CancellationToken cancellationToken)
    {
        var entity = await context.Weapons
            .AsNoTracking()
            .FirstOrDefaultAsync(w => w.Title == title, cancellationToken);

        return entity is null ? Option<Weapon>.None : Option<Weapon>.Some(entity);
    }

    public async Task<IReadOnlyList<Weapon>> GetAllAsync(CancellationToken cancellationToken)
    {
        return await context.Weapons
            .AsNoTracking()
            .Include(w => w.Categories)
                .ThenInclude(wc => wc.Category)
            .Include(w => w.Images)
            .OrderBy(w => w.CreatedAt)
            .ToListAsync(cancellationToken);
    }

    public async Task<Weapon> AddAsync(Weapon weapon, CancellationToken cancellationToken)
    {
        await context.Weapons.AddAsync(weapon, cancellationToken);
        await context.SaveChangesAsync(cancellationToken);
        return weapon;
    }

    public async Task<Weapon> UpdateAsync(Weapon weapon, CancellationToken cancellationToken)
    {
        context.Weapons.Update(weapon);
        await context.SaveChangesAsync(cancellationToken);
        return weapon;
    }

    public async Task<Weapon> DeleteAsync(Weapon weapon, CancellationToken cancellationToken)
    {
        context.Weapons.Remove(weapon);
        await context.SaveChangesAsync(cancellationToken);
        return weapon;
    }
}
