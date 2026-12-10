using Application.Common.Interfaces.Repositories;
using Application.Weapons.Errors;
using Domain.Categories;
using Domain.Weapons;
using FluentValidation;
using LanguageExt;
using MediatR;

namespace Application.Weapons.Commands;

public record UpdateWeaponCommand(
    Guid Id,
    string Title,
    string Description,
    IReadOnlyList<Guid> CategoryIds,
    WeaponSpecifications? Specifications) : IRequest<Either<WeaponError, Weapon>>;

public class UpdateWeaponCommandValidator : AbstractValidator<UpdateWeaponCommand>
{
    public UpdateWeaponCommandValidator()
    {
        RuleFor(x => x.Id)
            .NotEmpty();

        RuleFor(x => x.Title)
            .NotEmpty()
            .MinimumLength(3)
            .MaximumLength(255);

        RuleFor(x => x.Description)
            .NotEmpty()
            .MinimumLength(3)
            .MaximumLength(500);

        RuleFor(x => x.CategoryIds)
            .NotEmpty();

        RuleForEach(x => x.CategoryIds)
            .NotEmpty();
    }
}

public class UpdateWeaponCommandHandler(
    IWeaponRepository weaponRepository,
    ICategoryRepository categoryRepository,
    IWeaponCategoryRepository weaponCategoryRepository,
    IUnitOfWork unitOfWork)
    : IRequestHandler<UpdateWeaponCommand, Either<WeaponError, Weapon>>
{
    public async Task<Either<WeaponError, Weapon>> Handle(
        UpdateWeaponCommand request,
        CancellationToken cancellationToken)
    {
        var weaponId = new WeaponId(request.Id);

        await using var transaction = await unitOfWork.BeginTransactionAsync(cancellationToken);
        try
        {
            var existingWeapon = await weaponRepository.GetByIdAsync(weaponId, cancellationToken);

            var result = await existingWeapon.MatchAsync(
                Some: weapon => UpdateWeaponInternalAsync(weapon, request, cancellationToken),
                None: () => Task.FromResult<Either<WeaponError, Weapon>>(
                    new WeaponError.NotFound(weaponId)));

            if (result.IsRight)
            {
                await transaction.CommitAsync(cancellationToken);
            }
            else
            {
                await transaction.RollbackAsync(cancellationToken);
            }

            return result;
        }
        catch (Exception ex)
        {
            await transaction.RollbackAsync(cancellationToken);
            return new WeaponError.Unhandled(ex);
        }
    }

    private async Task<Either<WeaponError, Weapon>> UpdateWeaponInternalAsync(
        Weapon weapon,
        UpdateWeaponCommand request,
        CancellationToken cancellationToken)
    {
        var existingByTitle = await weaponRepository.GetByTitleAsync(request.Title, cancellationToken);

        var duplicateTitle = existingByTitle.Match(
            Some: other => other.Id != weapon.Id,
            None: () => false);

        if (duplicateTitle)
        {
            return new WeaponError.AlreadyExists(request.Title);
        }

        var requestedCategoryIds = request.CategoryIds
            .Distinct()
            .Select(id => new CategoryId(id))
            .ToList();

        var existingCategories = await categoryRepository.GetByIdsAsync(requestedCategoryIds, cancellationToken);
        var foundIds = existingCategories.Select(c => c.Id).ToHashSet();
        var missingIds = requestedCategoryIds.Where(id => !foundIds.Contains(id)).ToList();

        if (missingIds.Count > 0)
        {
            return new WeaponError.CategoriesNotFound(missingIds);
        }

        weapon.UpdateDetails(request.Title, request.Description, request.Specifications);

        var currentCategoryIds = weapon.Categories.Select(c => c.CategoryId).ToHashSet();
        var requestedSet = requestedCategoryIds.ToHashSet();

        var toRemove = weapon.Categories
            .Where(link => !requestedSet.Contains(link.CategoryId))
            .ToList();

        var toAdd = requestedCategoryIds
            .Where(id => !currentCategoryIds.Contains(id))
            .Select(id => WeaponCategory.New(weapon.Id, id))
            .ToList();

        if (toRemove.Count > 0)
        {
            await weaponCategoryRepository.RemoveRangeAsync(toRemove, cancellationToken);
        }

        if (toAdd.Count > 0)
        {
            await weaponCategoryRepository.AddRangeAsync(toAdd, cancellationToken);
        }

        await weaponRepository.UpdateAsync(weapon, cancellationToken);

        var reloaded = await weaponRepository.GetByIdAsync(weapon.Id, cancellationToken);
        return reloaded.Match<Either<WeaponError, Weapon>>(
            Some: updated => updated,
            None: () => new WeaponError.NotFound(weapon.Id));
    }
}
