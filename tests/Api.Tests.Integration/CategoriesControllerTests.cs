using System.Net;
using System.Net.Http.Json;
using Api.Dtos;
using Domain.Categories;
using FluentAssertions;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Tests.Common;
using Tests.Data;

namespace Api.Tests.Integration;

public class CategoriesControllerTests(IntegrationTestWebAppFactory factory) : BaseIntegrationTest(factory)
{
    private Category _seededCategory = null!;

    public override async Task InitializeAsync()
    {
        _seededCategory = CategoryDataFactory.CreateDomainEntity("Pistols");
        await DbContext.Categories.AddAsync(_seededCategory);
        await DbContext.SaveChangesAsync();
        DbContext.ChangeTracker.Clear();
    }

    [Fact]
    public async Task Create_ShouldReturnCreatedAndPersistCategory_WhenRequestIsValid()
    {
        // Arrange
        var request = CategoryDataFactory.CreateValidDto("Assault Rifles");

        // Act
        var response = await Client.PostAsJsonAsync("/categories", request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.Created);

        var created = await response.Content.ReadFromJsonAsync<CategoryDto>();
        created.Should().NotBeNull();
        created!.Name.Should().Be(request.Name);
        created.Id.Should().NotBeEmpty();

        var createdId = new CategoryId(created.Id);
        var dbCategory = await DbContext.Categories
            .AsNoTracking()
            .FirstOrDefaultAsync(c => c.Id == createdId);

        dbCategory.Should().NotBeNull();
        dbCategory!.Name.Should().Be(request.Name);
    }

    [Fact]
    public async Task Create_ShouldReturnConflict_WhenCategoryNameAlreadyExists()
    {
        // Arrange
        var request = CategoryDataFactory.CreateValidDto(_seededCategory.Name);

        // Act
        var response = await Client.PostAsJsonAsync("/categories", request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.Conflict);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public async Task Create_ShouldReturnBadRequest_WhenNameIsEmpty(string invalidName)
    {
        // Arrange
        var request = new CreateCategoryDto(invalidName);

        // Act
        var response = await Client.PostAsJsonAsync("/categories", request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        var problem = await response.Content.ReadFromJsonAsync<ValidationProblemDetails>();
        problem.Should().NotBeNull();
        problem!.Errors.Should().ContainKey("Name");
    }

    [Fact]
    public async Task Create_ShouldReturnBadRequest_WhenNameExceedsMaxLength()
    {
        // Arrange
        var request = CategoryDataFactory.CreateInvalidTooLongNameDto();

        // Act
        var response = await Client.PostAsJsonAsync("/categories", request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        var problem = await response.Content.ReadFromJsonAsync<ValidationProblemDetails>();
        problem.Should().NotBeNull();
        problem!.Errors.Should().ContainKey("Name");
    }

    [Fact]
    public async Task GetById_ShouldReturnOkWithCategory_WhenCategoryExists()
    {
        // Act
        var response = await Client.GetAsync($"/categories/{_seededCategory.Id.Value}");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var dto = await response.Content.ReadFromJsonAsync<CategoryDto>();
        dto.Should().NotBeNull();
        dto!.Id.Should().Be(_seededCategory.Id.Value);
        dto.Name.Should().Be(_seededCategory.Name);
    }

    [Fact]
    public async Task GetById_ShouldReturnNotFound_WhenCategoryDoesNotExist()
    {
        // Act
        var response = await Client.GetAsync($"/categories/{Guid.NewGuid()}");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task GetById_ShouldReturnBadRequest_WhenIdIsEmpty()
    {
        // Act
        var response = await Client.GetAsync($"/categories/{Guid.Empty}");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }
}
