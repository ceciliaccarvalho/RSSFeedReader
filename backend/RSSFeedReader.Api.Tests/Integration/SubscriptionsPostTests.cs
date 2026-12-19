using System.Net;
using System.Net.Http.Json;
using System.Text.Json;

namespace RSSFeedReader.Api.Tests.Integration;

public sealed class SubscriptionsPostTests
{
    [Fact]
    public async Task PostValidUrlCreatesSubscription()
    {
        var directory = CreateTestDirectory();
        try
        {
            var databasePath = Path.Combine(directory, "subscriptions.db");
            using var factory = new SubscriptionApiFactory(databasePath);
            using var client = factory.CreateClient();
            Assert.True(File.Exists(databasePath), $"Expected isolated database at {databasePath}.");

            const string url = "https://example.test/feed.xml";
            using var response = await client.PostAsJsonAsync("/api/subscriptions", new { url });

            Assert.Equal(HttpStatusCode.Created, response.StatusCode);
            using var body = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
            Assert.Equal(url, body.RootElement.GetProperty("url").GetString());
        }
        finally
        {
            Directory.Delete(directory, recursive: true);
        }
    }

    [Theory]
    [InlineData("")]
    [InlineData("  ")]
    public async Task PostBlankUrlReturnsBadRequest(string url)
    {
        var directory = CreateTestDirectory();
        try
        {
            using var factory = new SubscriptionApiFactory(Path.Combine(directory, "subscriptions.db"));
            using var client = factory.CreateClient();

            using var response = await client.PostAsJsonAsync("/api/subscriptions", new { url });

            Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        }
        finally
        {
            Directory.Delete(directory, recursive: true);
        }
    }

    [Fact]
    public async Task PostDuplicateUrlReturnsConflict()
    {
        var directory = CreateTestDirectory();
        try
        {
            using var factory = new SubscriptionApiFactory(Path.Combine(directory, "subscriptions.db"));
            using var client = factory.CreateClient();
            const string url = "https://example.test/feed.xml";

            using var firstResponse = await client.PostAsJsonAsync("/api/subscriptions", new { url });
            using var duplicateResponse = await client.PostAsJsonAsync("/api/subscriptions", new { url });

            Assert.Equal(HttpStatusCode.Created, firstResponse.StatusCode);
            Assert.Equal(HttpStatusCode.Conflict, duplicateResponse.StatusCode);
        }
        finally
        {
            Directory.Delete(directory, recursive: true);
        }
    }

    private static string CreateTestDirectory()
    {
        var directory = Path.Combine(Path.GetTempPath(), $"rss-feed-reader-{Guid.NewGuid():N}");
        Directory.CreateDirectory(directory);
        return directory;
    }
}
