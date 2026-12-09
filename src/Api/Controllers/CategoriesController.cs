using Api.Dtos;
using Api.Errors;
using Application.Categories.Commands;
using Application.Categories.Errors;
using Application.Common.Interfaces.Queries;
using Domain.Categories;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers;

[ApiController]
[Route("categories")]
public class CategoriesController(ISender sender, ICategoryQueries categoryQueries) : ControllerBase
{
    [HttpPost]
    public async Task<ActionResult<CategoryDto>> Create(
        [FromBody] CreateCategoryDto request,
        CancellationToken cancellationToken)
    {
        var command = new CreateCategoryCommand(request.Name);
        var result = await sender.Send(command, cancellationToken);

        return result.Match<ActionResult<CategoryDto>>(
            Right: category => CreatedAtAction(
                nameof(GetById),
                new { id = category.Id.Value },
                CategoryDto.FromDomainModel(category)),
            Left: error => error.ToObjectResult());
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<CategoryDto>> GetById(
        [FromRoute] Guid id,
        CancellationToken cancellationToken)
    {
        if (id == Guid.Empty)
        {
            ModelState.AddModelError(nameof(id), "Id must not be empty.");
            return ValidationProblem(ModelState);
        }

        var categoryId = new CategoryId(id);
        var category = await categoryQueries.GetByIdAsync(categoryId, cancellationToken);

        return category.Match<ActionResult<CategoryDto>>(
            Some: c => Ok(CategoryDto.FromDomainModel(c)),
            None: () => new CategoryError.NotFound(categoryId).ToObjectResult());
    }
}
