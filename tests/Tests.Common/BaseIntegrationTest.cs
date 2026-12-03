using System.Net.Http.Headers;
using Infrastructure.Persistence;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace Tests.Common;

public abstract class BaseIntegrationTest : IClassFixture<IntegrationTestWebFactory>
{
    protected readonly ApplicationDbContext Context;
    protected readonly HttpClient Client;
    protected readonly TestNotificationService NotificationService;
    protected readonly TestFileStorage FileStorage;

    protected BaseIntegrationTest(IntegrationTestWebFactory factory)
    {
        var scope = factory.Services.CreateScope();

        Context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        Client = factory.WithWebHostBuilderMock()
            .CreateClient(new WebApplicationFactoryClientOptions
            {
                AllowAutoRedirect = false
            });

        Client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue(scheme: "TestScheme");

        NotificationService = factory.NotificationService;
        FileStorage = factory.FileStorage;
    }

    protected async Task ClearDatabase()
    {
        Context.Books.RemoveRange(Context.Books);
        await Context.SaveChangesAsync();

        Context.Genres.RemoveRange(Context.Genres);
        Context.Authors.RemoveRange(Context.Authors);
        Context.Publishers.RemoveRange(Context.Publishers);
        await Context.SaveChangesAsync();

        Context.ChangeTracker.Clear();
        NotificationService.Clear();
        FileStorage.Clear();
    }
}