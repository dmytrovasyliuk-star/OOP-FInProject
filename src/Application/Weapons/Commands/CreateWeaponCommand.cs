using Application.Common.Interfaces.Repositories;
using Application.Common.Interfaces.Services;
using Application.Weapons.Errors;
using Domain.Categories;
using Domain.Weapons;
using FluentValidation;
using LanguageExt;
using MediatR;

namespace Application.Weapons.Commands;

public record CreateWeaponCommand(
    string Title,
    string Description,
    IReadOnlyList<Guid> CategoryIds,
    WeaponSpecifications? Specifications) : IRequest<Either<WeaponError, Weapon>>;

public class CreateWeaponCommandValidator : AbstractValidator<CreateWeaponCommand>
{
    public CreateWeaponCommandValidator()
    {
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

public class CreateWeaponCommandHandler(
    IWeaponRepository weaponRepository,
    ICategoryRepository categoryRepository,
    INotificationService notificationService)
    : IRequestHandler<CreateWeaponCommand, Either<WeaponError, Weapon>>
{
    public async Task<Either<WeaponError, Weapon>> Handle(
        CreateWeaponCommand request,
        CancellationToken cancellationToken)
    {
        var existingWeapon = await weaponRepository.GetByTitleAsync(request.Title, cancellationToken);

        return await existingWeapon.MatchAsync(
            Some: _ => Task.FromResult<Either<WeaponError, Weapon>>(
                new WeaponError.AlreadyExists(request.Title)),
            None: () => CreateWeaponAsync(request, cancellationToken));
    }

    private async Task<Either<WeaponError, Weapon>> CreateWeaponAsync(
        CreateWeaponCommand request,
        CancellationToken cancellationToken)
    {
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

        try
        {
            var weaponId = WeaponId.New();
            var weapon = Weapon.New(weaponId, request.Title, request.Description, request.Specifications);

            foreach (var categoryId in requestedCategoryIds)
            {
                weapon.Categories.Add(WeaponCategory.New(weaponId, categoryId));
            }

            var created = await weaponRepository.AddAsync(weapon, cancellationToken);
            var reloaded = await weaponRepository.GetByIdAsync(created.Id, cancellationToken);
            var resultWeapon = reloaded.IfNone(created);

            await notificationService.SendWeaponCreatedNotificationAsync(resultWeapon, cancellationToken);

            return resultWeapon;
        }
        catch (Exception ex)
        {
            return new WeaponError.Unhandled(ex);
        }
    }
}
