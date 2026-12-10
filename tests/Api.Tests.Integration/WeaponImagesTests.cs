using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using Api.Dtos;
using Domain.Categories;
using Domain.Weapons;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Tests.Common;
using Tests.Data;

namespace Api.Tests.Integration;

public class WeaponImagesTests(IntegrationTestWebAppFactory factory) : BaseIntegrationTest(factory)
{
    private Category _seededCategory = null!;
    private Weapon _seededWeapon = null!;

    public override async Task InitializeAsync()
    {
        _seededCategory = CategoryDataFactory.CreateDomainEntity("Assault Rifles");
        _seededWeapon = WeaponDataFactory.CreateDomainEntity(_seededCategory.Id, "AK-74M");

        await DbContext.Categories.AddAsync(_seededCategory);
        await DbContext.Weapons.AddAsync(_seededWeapon);
        await DbContext.SaveChangesAsync();
        DbContext.ChangeTracker.Clear();
    }

    [Fact]
    public async Task UploadImage_ShouldReturnCreatedPersistMetadataAndSaveFile_WhenFileIsValid()
    {
        // Arrange
        var fileBytes = new byte[] { 0xFF, 0xD8, 0xFF, 0xE0, 0x10, 0x20, 0x30 };
        using var formData = CreateMultipartFileContent(fileBytes, "ak74m.jpg", "image/jpeg");

        // Act
        var response = await Client.PostAsync($"/weapons/{_seededWeapon.Id.Value}/images", formData);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.Created);

        var created = await response.Content.ReadFromJsonAsync<WeaponImageDto>();
        created.Should().NotBeNull();
        created!.Id.Should().NotBeEmpty();
        created.OriginalName.Should().Be("ak74m.jpg");

        var imageId = new WeaponImageId(created.Id);
        var dbImage = await DbContext.WeaponImages
            .AsNoTracking()
            .FirstOrDefaultAsync(i => i.Id == imageId);

        dbImage.Should().NotBeNull();
        dbImage!.OriginalName.Should().Be("ak74m.jpg");
        dbImage.WeaponId.Should().Be(_seededWeapon.Id);

        var expectedStoragePath = $"{_seededWeapon.Id.Value}/{created.Id}.jpg";
        FileStorageService.SavedFiles.Should().ContainKey(expectedStoragePath);
        FileStorageService.SavedFiles[expectedStoragePath].Should().Equal(fileBytes);
    }

    [Fact]
    public async Task UploadImage_ShouldReturnNotFoundAndNotSaveFile_WhenWeaponDoesNotExist()
    {
        // Arrange
        var fileBytes = new byte[] { 0x89, 0x50, 0x4E, 0x47 };
        using var formData = CreateMultipartFileContent(fileBytes, "ghost.png", "image/png");

        // Act
        var response = await Client.PostAsync($"/weapons/{Guid.NewGuid()}/images", formData);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
        FileStorageService.SavedFiles.Should().BeEmpty();
    }

    [Fact]
    public async Task UploadImage_ShouldReturnBadRequest_WhenFileIsEmpty()
    {
        // Arrange
        using var formData = CreateMultipartFileContent([], "empty.jpg", "image/jpeg");

        // Act
        var response = await Client.PostAsync($"/weapons/{_seededWeapon.Id.Value}/images", formData);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        FileStorageService.SavedFiles.Should().BeEmpty();
    }

    [Fact]
    public async Task UploadImage_ShouldReturnBadRequest_WhenFileFieldIsMissing()
    {
        // Arrange
        using var emptyForm = new MultipartFormDataContent
        {
            { new StringContent("ignored"), "note" }
        };

        // Act
        var response = await Client.PostAsync($"/weapons/{_seededWeapon.Id.Value}/images", emptyForm);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        FileStorageService.SavedFiles.Should().BeEmpty();
    }

    private static MultipartFormDataContent CreateMultipartFileContent(
        byte[] bytes,
        string fileName,
        string contentType)
    {
        var form = new MultipartFormDataContent();
        var fileContent = new ByteArrayContent(bytes);
        fileContent.Headers.ContentType = new MediaTypeHeaderValue(contentType);
        form.Add(fileContent, "file", fileName);
        return form;
    }
}