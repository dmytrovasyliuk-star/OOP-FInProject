using System.Net;
using System.Net.Http.Json;
using Api.Dtos;
using Domain.Categories;
using Domain.Weapons;
using FluentAssertions;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Tests.Common;
using Tests.Data;

namespace Api.Tests.Integration;

public class WeaponsControllerTests(IntegrationTestWebAppFactory factory) : BaseIntegrationTest(factory)
{
    private Category _seededCategory = null!;
    private Weapon _seededWeapon = null!;

    public override async Task InitializeAsync()
    {
        _seededCategory = CategoryDataFactory.CreateDomainEntity("Assault Rifles");
        _seededWeapon = WeaponDataFactory.CreateDomainEntity(_seededCategory.Id, "M4A1");
        _seededWeapon.Images.Add(WeaponImage.New(WeaponImageId.New(), _seededWeapon.Id, "m4a1_default.jpg"));

        await DbContext.Categories.AddAsync(_seededCategory);
        await DbContext.Weapons.AddAsync(_seededWeapon);
        await DbContext.SaveChangesAsync();
        DbContext.ChangeTracker.Clear();
    }

    [Fact]
    public async Task GetAll_ShouldReturnOkWithWeaponsAndCategories_WhenWeaponsExist()
    {
        // Arrange
        var secondWeapon = WeaponDataFactory.CreateDomainEntity(_seededCategory.Id, "AK-74M");
        await DbContext.Weapons.AddAsync(secondWeapon);
        await DbContext.SaveChangesAsync();
        DbContext.ChangeTracker.Clear();

        // Act
        var response = await Client.GetAsync("/weapons");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var weapons = await response.Content.ReadFromJsonAsync<List<WeaponDto>>();
        weapons.Should().NotBeNull();
        weapons!.Should().HaveCount(2);
        weapons.Select(w => w.Title).Should().Contain(["M4A1", "AK-74M"]);
        weapons.All(w => w.Categories.Any(c => c.Name == _seededCategory.Name)).Should().BeTrue();
    }

    [Fact]
    public async Task GetAll_ShouldReturnEmptyList_WhenNoWeaponsExist()
    {
        // Arrange
        await DbContext.Database.ExecuteSqlRawAsync(
            "TRUNCATE TABLE weapon_categories, weapon_images, weapons RESTART IDENTITY CASCADE;");

        // Act
        var response = await Client.GetAsync("/weapons");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var weapons = await response.Content.ReadFromJsonAsync<List<WeaponDto>>();
        weapons.Should().NotBeNull();
        weapons!.Should().BeEmpty();
    }

    [Fact]
    public async Task Create_ShouldReturnCreatedPersistWeaponAndSendNotification_WhenRequestIsValid()
    {
        // Arrange
        var specs = WeaponDataFactory.CreateValidSpecificationsDto(".338 Lapua Magnum", 6.5m, 690, "Accuracy International", 5);
        var request = WeaponDataFactory.CreateValidCreateDto([_seededCategory.Id.Value], "AWM Sniper", "Long-range bolt-action sniper rifle", specs);

        // Act
        var response = await Client.PostAsJsonAsync("/weapons", request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.Created);

        var created = await response.Content.ReadFromJsonAsync<WeaponDto>();
        created.Should().NotBeNull();
        created!.Title.Should().Be(request.Title);
        created.Description.Should().Be(request.Description);
        created.Specifications.Caliber.Should().Be(".338 Lapua Magnum");
        created.Categories.Should().ContainSingle(c => c.Id == _seededCategory.Id.Value && c.Name == _seededCategory.Name);

        var createdId = new WeaponId(created.Id);
        var dbWeapon = await DbContext.Weapons
            .AsNoTracking()
            .Include(w => w.Categories)
            .FirstOrDefaultAsync(w => w.Id == createdId);

        dbWeapon.Should().NotBeNull();
        dbWeapon!.Title.Should().Be(request.Title);
        dbWeapon.Specifications.Manufacturer.Should().Be("Accuracy International");
        dbWeapon.Categories.Should().ContainSingle(c => c.CategoryId == _seededCategory.Id);

        NotificationService.SentNotifications.Should().ContainSingle(w => w.Title == request.Title);
    }

    [Fact]
    public async Task Create_ShouldReturnConflictAndNotSendNotification_WhenTitleAlreadyExists()
    {
        // Arrange
        var request = WeaponDataFactory.CreateValidCreateDto([_seededCategory.Id.Value], _seededWeapon.Title);

        // Act
        var response = await Client.PostAsJsonAsync("/weapons", request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.Conflict);
        NotificationService.SentNotifications.Should().BeEmpty();
    }

    [Fact]
    public async Task Create_ShouldReturnNotFound_WhenCategoryDoesNotExist()
    {
        // Arrange
        var request = WeaponDataFactory.CreateValidCreateDto([Guid.NewGuid()], "HK416");

        // Act
        var response = await Client.PostAsJsonAsync("/weapons", request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
        NotificationService.SentNotifications.Should().BeEmpty();
    }

    [Fact]
    public async Task Create_ShouldReturnBadRequest_WhenValidationFails()
    {
        // Arrange
        var invalidRequest = new CreateWeaponDto("AB", "No", [], null);

        // Act
        var response = await Client.PostAsJsonAsync("/weapons", invalidRequest);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        var problem = await response.Content.ReadFromJsonAsync<ValidationProblemDetails>();
        problem.Should().NotBeNull();
        problem!.Errors.Should().ContainKeys("Title", "Description", "CategoryIds");
    }

    [Fact]
    public async Task Update_ShouldReturnOkAndUpdateWeaponDetailsAndCategories_WhenRequestIsValid()
    {
        // Arrange
        var newCategory = CategoryDataFactory.CreateDomainEntity("Carbines");
        await DbContext.Categories.AddAsync(newCategory);
        await DbContext.SaveChangesAsync();
        DbContext.ChangeTracker.Clear();

        var newSpecs = WeaponDataFactory.CreateValidSpecificationsDto("5.56x45mm NATO", 2.9m, 368, "Colt Defense", 30);
        var updateRequest = WeaponDataFactory.CreateValidUpdateDto(
            _seededWeapon.Id.Value,
            [newCategory.Id.Value],
            "M4A1 Carbine Tactical",
            "Updated carbine configuration",
            newSpecs);

        // Act
        var response = await Client.PutAsJsonAsync("/weapons", updateRequest);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var updated = await response.Content.ReadFromJsonAsync<WeaponDto>();
        updated.Should().NotBeNull();
        updated!.Title.Should().Be("M4A1 Carbine Tactical");
        updated.UpdatedAt.Should().NotBeNull();
        updated.Specifications.Manufacturer.Should().Be("Colt Defense");
        updated.Categories.Should().ContainSingle(c => c.Id == newCategory.Id.Value && c.Name == "Carbines");

        var dbWeapon = await DbContext.Weapons
            .AsNoTracking()
            .Include(w => w.Categories)
            .FirstOrDefaultAsync(w => w.Id == _seededWeapon.Id);

        dbWeapon.Should().NotBeNull();
        dbWeapon!.Title.Should().Be("M4A1 Carbine Tactical");
        dbWeapon.Categories.Should().ContainSingle(c => c.CategoryId == newCategory.Id);
        dbWeapon.Categories.Should().NotContain(c => c.CategoryId == _seededCategory.Id);
    }

    [Fact]
    public async Task Update_ShouldReturnNotFound_WhenWeaponDoesNotExist()
    {
        // Arrange
        var updateRequest = WeaponDataFactory.CreateValidUpdateDto(Guid.NewGuid(), [_seededCategory.Id.Value]);

        // Act
        var response = await Client.PutAsJsonAsync("/weapons", updateRequest);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task Update_ShouldReturnNotFound_WhenCategoryDoesNotExist()
    {
        // Arrange
        var updateRequest = WeaponDataFactory.CreateValidUpdateDto(_seededWeapon.Id.Value, [Guid.NewGuid()]);

        // Act
        var response = await Client.PutAsJsonAsync("/weapons", updateRequest);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task Update_ShouldReturnConflict_WhenAnotherWeaponHasSameTitle()
    {
        // Arrange
        var secondWeapon = WeaponDataFactory.CreateDomainEntity(_seededCategory.Id, "ACR");
        await DbContext.Weapons.AddAsync(secondWeapon);
        await DbContext.SaveChangesAsync();
        DbContext.ChangeTracker.Clear();

        var updateRequest = WeaponDataFactory.CreateValidUpdateDto(secondWeapon.Id.Value, [_seededCategory.Id.Value], _seededWeapon.Title);

        // Act
        var response = await Client.PutAsJsonAsync("/weapons", updateRequest);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.Conflict);
    }

    [Fact]
    public async Task Update_ShouldReturnBadRequest_WhenValidationFails()
    {
        // Arrange
        var invalidRequest = new UpdateWeaponDto(Guid.Empty, "AB", "No", [], null);

        // Act
        var response = await Client.PutAsJsonAsync("/weapons", invalidRequest);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        var problem = await response.Content.ReadFromJsonAsync<ValidationProblemDetails>();
        problem.Should().NotBeNull();
        problem!.Errors.Should().ContainKeys("Id", "Title", "Description", "CategoryIds");
    }

    [Fact]
    public async Task Delete_ShouldReturnNoContentAndCascadeRemoveWeaponLinksAndImages_WhenWeaponExists()
    {
        // Act
        var response = await Client.DeleteAsync($"/weapons/{_seededWeapon.Id.Value}");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.NoContent);

        var dbWeapon = await DbContext.Weapons
            .AsNoTracking()
            .FirstOrDefaultAsync(w => w.Id == _seededWeapon.Id);
        dbWeapon.Should().BeNull();

        var dbLinks = await DbContext.WeaponCategories
            .AsNoTracking()
            .Where(wc => wc.WeaponId == _seededWeapon.Id)
            .ToListAsync();
        dbLinks.Should().BeEmpty();

        var dbImages = await DbContext.WeaponImages
            .AsNoTracking()
            .Where(wi => wi.WeaponId == _seededWeapon.Id)
            .ToListAsync();
        dbImages.Should().BeEmpty();
    }

    [Fact]
    public async Task Delete_ShouldReturnNotFound_WhenWeaponDoesNotExist()
    {
        // Act
        var response = await Client.DeleteAsync($"/weapons/{Guid.NewGuid()}");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }
}
