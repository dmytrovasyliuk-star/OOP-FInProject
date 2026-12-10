using System.Net;
using System.Net.Http.Json;
using Api.Dtos;
using Domain.Weapons;
using FluentAssertions;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Tests.Common;
using Tests.Data;

namespace Api.Tests.Integration;

public class WeaponsControllerTests(IntegrationTestWebAppFactory factory) : BaseIntegrationTest(factory)
{
    [Fact]
    public async Task GetAll_ShouldReturnOkWithWeaponsAndCategories_WhenWeaponsExist()
    {
        // Arrange
        var category = CategoryDataFactory.CreateDomainEntity("Assault Rifles");
        var weapon1 = WeaponDataFactory.CreateDomainEntity(category.Id, "M4A1");
        var weapon2 = WeaponDataFactory.CreateDomainEntity(category.Id, "AK-74M");

        await DbContext.Categories.AddAsync(category);
        await DbContext.Weapons.AddRangeAsync(weapon1, weapon2);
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
        weapons.All(w => w.Categories.Any(c => c.Name == "Assault Rifles")).Should().BeTrue();
    }

    [Fact]
    public async Task GetAll_ShouldReturnEmptyList_WhenNoWeaponsExist()
    {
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
        var category = CategoryDataFactory.CreateDomainEntity("Sniper Rifles");
        await DbContext.Categories.AddAsync(category);
        await DbContext.SaveChangesAsync();
        DbContext.ChangeTracker.Clear();

        var specs = WeaponDataFactory.CreateValidSpecificationsDto(".338 Lapua Magnum", 6.5m, 690, "Accuracy International", 5);
        var request = WeaponDataFactory.CreateValidCreateDto([category.Id.Value], "AWM Sniper", "Long-range bolt-action sniper rifle", specs);

        // Act
        var response = await Client.PostAsJsonAsync("/weapons", request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.Created);

        var created = await response.Content.ReadFromJsonAsync<WeaponDto>();
        created.Should().NotBeNull();
        created!.Title.Should().Be(request.Title);
        created.Description.Should().Be(request.Description);
        created.Specifications.Caliber.Should().Be(".338 Lapua Magnum");
        created.Categories.Should().ContainSingle(c => c.Id == category.Id.Value);

        var createdId = new WeaponId(created.Id);
        var dbWeapon = await DbContext.Weapons
            .AsNoTracking()
            .Include(w => w.Categories)
            .FirstOrDefaultAsync(w => w.Id == createdId);

        dbWeapon.Should().NotBeNull();
        dbWeapon!.Title.Should().Be(request.Title);
        dbWeapon.Specifications.Manufacturer.Should().Be("Accuracy International");
        dbWeapon.Categories.Should().ContainSingle(c => c.CategoryId == category.Id);

        NotificationService.SentNotifications.Should().ContainSingle(w => w.Title == request.Title);
    }

    [Fact]
    public async Task Create_ShouldReturnConflictAndNotSendNotification_WhenTitleAlreadyExists()
    {
        // Arrange
        var category = CategoryDataFactory.CreateDomainEntity("Pistols");
        var existingWeapon = WeaponDataFactory.CreateDomainEntity(category.Id, "Glock 17");
        await DbContext.Categories.AddAsync(category);
        await DbContext.Weapons.AddAsync(existingWeapon);
        await DbContext.SaveChangesAsync();
        DbContext.ChangeTracker.Clear();

        var request = WeaponDataFactory.CreateValidCreateDto([category.Id.Value], "Glock 17");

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
        var oldCategory = CategoryDataFactory.CreateDomainEntity("Submachine Guns");
        var newCategory = CategoryDataFactory.CreateDomainEntity("Carbines");
        var weapon = WeaponDataFactory.CreateDomainEntity(oldCategory.Id, "MP5");

        await DbContext.Categories.AddRangeAsync(oldCategory, newCategory);
        await DbContext.Weapons.AddAsync(weapon);
        await DbContext.SaveChangesAsync();
        DbContext.ChangeTracker.Clear();

        var newSpecs = WeaponDataFactory.CreateValidSpecificationsDto("9x19mm", 2.54m, 225, "Heckler & Koch", 30);
        var updateRequest = WeaponDataFactory.CreateValidUpdateDto(
            weapon.Id.Value,
            [newCategory.Id.Value],
            "MP5A5 Tactical",
            "Updated submachine gun configuration",
            newSpecs);

        // Act
        var response = await Client.PutAsJsonAsync("/weapons", updateRequest);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var updated = await response.Content.ReadFromJsonAsync<WeaponDto>();
        updated.Should().NotBeNull();
        updated!.Title.Should().Be("MP5A5 Tactical");
        updated.UpdatedAt.Should().NotBeNull();
        updated.Specifications.Manufacturer.Should().Be("Heckler & Koch");
        updated.Categories.Should().ContainSingle(c => c.Id == newCategory.Id.Value && c.Name == "Carbines");

        var dbWeapon = await DbContext.Weapons
            .AsNoTracking()
            .Include(w => w.Categories)
            .FirstOrDefaultAsync(w => w.Id == weapon.Id);

        dbWeapon.Should().NotBeNull();
        dbWeapon!.Title.Should().Be("MP5A5 Tactical");
        dbWeapon.Categories.Should().ContainSingle(c => c.CategoryId == newCategory.Id);
    }

    [Fact]
    public async Task Update_ShouldReturnNotFound_WhenWeaponDoesNotExist()
    {
        // Arrange
        var category = CategoryDataFactory.CreateDomainEntity("Shotguns");
        await DbContext.Categories.AddAsync(category);
        await DbContext.SaveChangesAsync();
        DbContext.ChangeTracker.Clear();

        var updateRequest = WeaponDataFactory.CreateValidUpdateDto(Guid.NewGuid(), [category.Id.Value]);

        // Act
        var response = await Client.PutAsJsonAsync("/weapons", updateRequest);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task Update_ShouldReturnConflict_WhenAnotherWeaponHasSameTitle()
    {
        // Arrange
        var category = CategoryDataFactory.CreateDomainEntity("Rifles");
        var weapon1 = WeaponDataFactory.CreateDomainEntity(category.Id, "SCAR-L");
        var weapon2 = WeaponDataFactory.CreateDomainEntity(category.Id, "ACR");

        await DbContext.Categories.AddAsync(category);
        await DbContext.Weapons.AddRangeAsync(weapon1, weapon2);
        await DbContext.SaveChangesAsync();
        DbContext.ChangeTracker.Clear();

        var updateRequest = WeaponDataFactory.CreateValidUpdateDto(weapon2.Id.Value, [category.Id.Value], "SCAR-L");

        // Act
        var response = await Client.PutAsJsonAsync("/weapons", updateRequest);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.Conflict);
    }

    [Fact]
    public async Task Delete_ShouldReturnNoContentAndRemoveWeapon_WhenWeaponExists()
    {
        // Arrange
        var category = CategoryDataFactory.CreateDomainEntity("Machine Guns");
        var weapon = WeaponDataFactory.CreateDomainEntity(category.Id, "M249 SAW");

        await DbContext.Categories.AddAsync(category);
        await DbContext.Weapons.AddAsync(weapon);
        await DbContext.SaveChangesAsync();
        DbContext.ChangeTracker.Clear();

        // Act
        var response = await Client.DeleteAsync($"/weapons/{weapon.Id.Value}");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.NoContent);

        var dbWeapon = await DbContext.Weapons
            .AsNoTracking()
            .FirstOrDefaultAsync(w => w.Id == weapon.Id);

        dbWeapon.Should().BeNull();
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
