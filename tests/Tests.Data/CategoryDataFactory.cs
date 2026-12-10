using Api.Dtos;
using Domain.Categories;

namespace Tests.Data;

public static class CategoryDataFactory
{
    public static CreateCategoryDto CreateValidDto(string? name = null)
        => new(name ?? $"Category-{Guid.NewGuid():N}");

    public static CreateCategoryDto CreateInvalidTooLongNameDto()
        => new(new string('A', 256));

    public static Category CreateDomainEntity(string? name = null)
        => Category.New(CategoryId.New(), name ?? $"Category-{Guid.NewGuid():N}");
}
