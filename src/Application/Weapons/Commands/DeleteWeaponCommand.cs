using Application.Common.Interfaces.Repositories;
using Application.Weapons.Errors;
using Domain.Weapons;
using FluentValidation;
using LanguageExt;
using MediatR;

using Unit = LanguageExt.Unit;

namespace Application.Weapons.Commands;

public record DeleteWeaponCommand(Guid Id) : IRequest<Either<WeaponError, Unit>>;

public class DeleteWeaponCommandValidator : AbstractValidator<DeleteWeaponCommand>
{
    public DeleteWeaponCommandValidator()
    {
        RuleFor(x => x.Id)
            .NotEmpty();
    }
}

public class DeleteWeaponCommandHandler(IWeaponRepository weaponRepository)
    : IRequestHandler<DeleteWeaponCommand, Either<WeaponError, Unit>>
{
    public async Task<Either<WeaponError, Unit>> Handle(
        DeleteWeaponCommand request,
        CancellationToken cancellationToken)
    {
        var weaponId = new WeaponId(request.Id);
        var existingWeapon = await weaponRepository.GetByIdAsync(weaponId, cancellationToken);

        return await existingWeapon.MatchAsync(
            Some: async weapon =>
            {
                try
                {
                    await weaponRepository.DeleteAsync(weapon, cancellationToken);
                    return Either<WeaponError, Unit>.Right(Unit.Default);
                }
                catch (Exception ex)
                {
                    return Either<WeaponError, Unit>.Left(new WeaponError.Unhandled(ex));
                }
            },
            None: () => Task.FromResult<Either<WeaponError, Unit>>(
                new WeaponError.NotFound(weaponId)));
    }
}
