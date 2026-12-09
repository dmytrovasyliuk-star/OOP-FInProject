using Domain.Categories;

namespace Application.Categories.Errors;

public abstract record CategoryError
{
    public sealed record AlreadyExists(string Name) : CategoryError;
    public sealed record NotFound(CategoryId Id) : CategoryError;
    public sealed record Unhandled(Exception Exception) : CategoryError;
}
