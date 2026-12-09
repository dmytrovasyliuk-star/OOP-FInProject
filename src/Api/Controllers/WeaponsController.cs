using Api.Dtos;
using Api.Errors;
using Application.Common.Interfaces.Queries;
using Application.Weapons.Commands;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers;

[ApiController]
[Route("weapons")]
public class WeaponsController(ISender sender, IWeaponQueries weaponQueries) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<WeaponDto>>> GetAll(CancellationToken cancellationToken)
    {
        var weapons = await weaponQueries.GetAllAsync(cancellationToken);
        var response = weapons.Select(WeaponDto.FromDomainModel).ToList();
        return Ok(response);
    }

    [HttpPost]
    public async Task<ActionResult<WeaponDto>> Create(
        [FromBody] CreateWeaponDto request,
        CancellationToken cancellationToken)
    {
        var command = new CreateWeaponCommand(
            request.Title,
            request.Description,
            request.CategoryIds,
            request.Specifications?.ToDomainModel());

        var result = await sender.Send(command, cancellationToken);

        return result.Match<ActionResult<WeaponDto>>(
            Right: weapon => StatusCode(StatusCodes.Status201Created, WeaponDto.FromDomainModel(weapon)),
            Left: error => error.ToObjectResult());
    }

    [HttpPut]
    public async Task<ActionResult<WeaponDto>> Update(
        [FromBody] UpdateWeaponDto request,
        CancellationToken cancellationToken)
    {
        var command = new UpdateWeaponCommand(
            request.Id,
            request.Title,
            request.Description,
            request.CategoryIds,
            request.Specifications?.ToDomainModel());

        var result = await sender.Send(command, cancellationToken);

        return result.Match<ActionResult<WeaponDto>>(
            Right: weapon => Ok(WeaponDto.FromDomainModel(weapon)),
            Left: error => error.ToObjectResult());
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(
        [FromRoute] Guid id,
        CancellationToken cancellationToken)
    {
        var command = new DeleteWeaponCommand(id);
        var result = await sender.Send(command, cancellationToken);

        return result.Match<IActionResult>(
            Right: _ => NoContent(),
            Left: error => error.ToObjectResult());
    }

    [HttpPost("{id:guid}/images")]
    [Consumes("multipart/form-data")]
    public async Task<ActionResult<WeaponImageDto>> UploadImage(
        [FromRoute] Guid id,
        IFormFile file,
        CancellationToken cancellationToken)
    {
        if (file is null || file.Length == 0)
        {
            ModelState.AddModelError(nameof(file), "File is required.");
            return ValidationProblem(ModelState);
        }

        await using var stream = file.OpenReadStream();
        var command = new UploadWeaponImageCommand(id, file.FileName, stream);
        var result = await sender.Send(command, cancellationToken);

        return result.Match<ActionResult<WeaponImageDto>>(
            Right: image => StatusCode(StatusCodes.Status201Created, WeaponImageDto.FromDomainModel(image)),
            Left: error => error.ToObjectResult());
    }
}
