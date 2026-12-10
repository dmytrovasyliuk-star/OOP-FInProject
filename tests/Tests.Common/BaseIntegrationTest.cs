using Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Tests.Common.Doubles;
using Xunit;

namespace Tests.Common;

public abstract class BaseIntegrationTest : IClassFixture<IntegrationTestWebAppFactory>, IAsyncLifetime
{
    private readonly IServiceScope _scope;

    protected HttpClient Client { get; }
    protected ApplicationDbContext DbContext { get; }
    protected FakeNotificationService NotificationService { get; }
    protected FakeFileStorageService FileStorageService { get; }

    protected BaseIntegrationTest(IntegrationTestWebAppFactory factory)
    {
        Client = factory.CreateClient();
        _scope = factory.Services.CreateScope();
        DbContext = _scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        NotificationService = factory.NotificationService;
        FileStorageService = factory.FileStorageService;
    }

    public virtual Task InitializeAsync() => Task.CompletedTask;

    public virtual async Task DisposeAsync()
    {
        NotificationService.Clear();
        FileStorageService.Clear();

        await DbContext.Database.ExecuteSqlRawAsync(
            "TRUNCATE TABLE weapon_categories, weapon_images, weapons, categories RESTART IDENTITY CASCADE;");

        _scope.Dispose();
        Client.Dispose();
    }
}
