using Application.Categories.Errors;
using Application.Weapons.Errors;
using Microsoft.AspNetCore.Mvc;

namespace Api.Errors;

public static class ErrorMappings
{
    public static ObjectResult ToObjectResult(this CategoryError error) => error switch
    {
        CategoryError.AlreadyExists e => new ConflictObjectResult(new ProblemDetails
        {
            Status = StatusCodes.Status409Conflict,
            Title = "Category already exists",
            Detail = $"Category with name '{e.Name}' already exists."
        }),
        CategoryError.NotFound e => new NotFoundObjectResult(new ProblemDetails
        {
            Status = StatusCodes.Status404NotFound,
            Title = "Category not found",
            Detail = $"Category with id '{e.Id.Value}' was not found."
        }),
        CategoryError.Unhandled e => new ObjectResult(new ProblemDetails
        {
            Status = StatusCodes.Status500InternalServerError,
            Title = "An unexpected error occurred",
            Detail = e.Exception.Message
        })
        { StatusCode = StatusCodes.Status500InternalServerError },
        _ => new ObjectResult(new ProblemDetails
        {
            Status = StatusCodes.Status500InternalServerError,
            Title = "An unexpected error occurred"
        })
        { StatusCode = StatusCodes.Status500InternalServerError }
    };

    public static ObjectResult ToObjectResult(this WeaponError error) => error switch
    {
        WeaponError.AlreadyExists e => new ConflictObjectResult(new ProblemDetails
        {
            Status = StatusCodes.Status409Conflict,
            Title = "Weapon already exists",
            Detail = $"Weapon with title '{e.Title}' already exists."
        }),
        WeaponError.NotFound e => new NotFoundObjectResult(new ProblemDetails
        {
            Status = StatusCodes.Status404NotFound,
            Title = "Weapon not found",
            Detail = $"Weapon with id '{e.Id.Value}' was not found."
        }),
        WeaponError.CategoriesNotFound e => new NotFoundObjectResult(new ProblemDetails
        {
            Status = StatusCodes.Status404NotFound,
            Title = "Categories not found",
            Detail = $"Categories not found: {string.Join(", ", e.MissingIds.Select(id => id.Value))}"
        }),
        WeaponError.Unhandled e => new ObjectResult(new ProblemDetails
        {
            Status = StatusCodes.Status500InternalServerError,
            Title = "An unexpected error occurred",
            Detail = e.Exception.Message
        })
        { StatusCode = StatusCodes.Status500InternalServerError },
        _ => new ObjectResult(new ProblemDetails
        {
            Status = StatusCodes.Status500InternalServerError,
            Title = "An unexpected error occurred"
        })
        { StatusCode = StatusCodes.Status500InternalServerError }
    };
}
