using Application.Common.Interfaces.Repositories;
using Application.Common.Interfaces.Services;
using Application.Weapons.Errors;
using Domain.Weapons;
using FluentValidation;
using LanguageExt;
using MediatR;

namespace Application.Weapons.Commands;

public record UploadWeaponImageCommand(
    Guid WeaponId,
    string OriginalFileName,
    Stream Content) : IRequest<Either<WeaponError, WeaponImage>>;

public class UploadWeaponImageCommandValidator : AbstractValidator<UploadWeaponImageCommand>
{
    public UploadWeaponImageCommandValidator()
    {
        RuleFor(x => x.WeaponId)
            .NotEmpty();

        RuleFor(x => x.OriginalFileName)
            .NotEmpty()
            .MaximumLength(255);

        RuleFor(x => x.Content)
            .NotNull();
    }
}

public class UploadWeaponImageCommandHandler(
    IWeaponRepository weaponRepository,
    IWeaponImageRepository weaponImageRepository,
    IFileStorageService fileStorageService)
    : IRequestHandler<UploadWeaponImageCommand, Either<WeaponError, WeaponImage>>
{
    public async Task<Either<WeaponError, WeaponImage>> Handle(
        UploadWeaponImageCommand request,
        CancellationToken cancellationToken)
    {
        var weaponId = new WeaponId(request.WeaponId);
        var existingWeapon = await weaponRepository.GetByIdAsync(weaponId, cancellationToken);

        return await existingWeapon.MatchAsync<Either<WeaponError, WeaponImage>>(
            Some: async weapon =>
            {
                try
                {
                    var imageId = WeaponImageId.New();
                    var image = WeaponImage.New(imageId, weapon.Id, request.OriginalFileName);
                    var created = await weaponImageRepository.AddAsync(image, cancellationToken);

                    var extension = Path.GetExtension(request.OriginalFileName);
                    var storagePath = $"{weapon.Id.Value}/{imageId.Value}{extension}";
                    await fileStorageService.SaveFileAsync(request.Content, storagePath, cancellationToken);

                    return created;
                }
                catch (Exception ex)
                {
                    return new WeaponError.Unhandled(ex);
                }
            },
            None: () => new WeaponError.NotFound(weaponId));
    }
}
