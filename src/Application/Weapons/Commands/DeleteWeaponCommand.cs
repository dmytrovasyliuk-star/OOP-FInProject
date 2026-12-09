using Application.Common.Interfaces.Repositories;
using Application.Weapons.Errors;
using Domain.Weapons;
using FluentValidation;
using LanguageExt;
using MediatR;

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

        return await existingWeapon.MatchAsync<Either<WeaponError, Unit>>(
            Some: async weapon =>
            {
                try
                {
                    await weaponRepository.DeleteAsync(weapon, cancellationToken);
                    return Unit.Default;
                }
                catch (Exception ex)
                {
                    return new WeaponError.Unhandled(ex);
                }
            },
            None: () => new WeaponError.NotFound(weaponId));
    }
}
