using Application.Categories.Errors;
using Application.Common.Interfaces.Repositories;
using Domain.Categories;
using FluentValidation;
using LanguageExt;
using MediatR;

namespace Application.Categories.Commands;

public record CreateCategoryCommand(string Name) : IRequest<Either<CategoryError, Category>>;

public class CreateCategoryCommandValidator : AbstractValidator<CreateCategoryCommand>
{
    public CreateCategoryCommandValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty()
            .MaximumLength(255);
    }
}

public class CreateCategoryCommandHandler(ICategoryRepository categoryRepository)
    : IRequestHandler<CreateCategoryCommand, Either<CategoryError, Category>>
{
    public async Task<Either<CategoryError, Category>> Handle(
        CreateCategoryCommand request,
        CancellationToken cancellationToken)
    {
        var existing = await categoryRepository.GetByNameAsync(request.Name, cancellationToken);

        return await existing.MatchAsync(
            Some: _ => Task.FromResult<Either<CategoryError, Category>>(
                new CategoryError.AlreadyExists(request.Name)),
            None: async () =>
            {
                try
                {
                    var category = Category.New(CategoryId.New(), request.Name);
                    return Either<CategoryError, Category>.Right(
                        await categoryRepository.AddAsync(category, cancellationToken));
                }
                catch (Exception ex)
                {
                    return Either<CategoryError, Category>.Left(new CategoryError.Unhandled(ex));
                }
            });
    }
}
