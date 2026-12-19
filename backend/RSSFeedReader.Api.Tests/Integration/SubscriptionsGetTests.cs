using System.Net;
using System.Net.Http.Json;
using System.Text.Json;

namespace RSSFeedReader.Api.Tests.Integration;

public sealed class SubscriptionsGetTests
{
    [Fact]
    public async Task GetEmptyDatabaseReturnsEmptyArray()
    {
        var directory = CreateTestDirectory();
        try
        {
            using var factory = new SubscriptionApiFactory(Path.Combine(directory, "subscriptions.db"));
            using var client = factory.CreateClient();

            using var response = await client.GetAsync("/api/subscriptions");

            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            using var body = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
            Assert.Equal(0, body.RootElement.GetArrayLength());
        }
        finally
        {
            Directory.Delete(directory, recursive: true);
        }
    }

    [Fact]
    public async Task GetReturnsSubscriptionsInInsertionOrderAfterHostRestart()
    {
        var directory = CreateTestDirectory();
        try
        {
            var databasePath = Path.Combine(directory, "subscriptions.db");
            string[] urls =
            [
                "https://example.test/first.xml",
                "https://example.test/second.xml"
            ];

            using (var firstFactory = new SubscriptionApiFactory(databasePath))
            using (var firstClient = firstFactory.CreateClient())
            {
                foreach (var url in urls)
                {
                    using var postResponse = await firstClient.PostAsJsonAsync(
                        "/api/subscriptions",
                        new { url });
                    Assert.Equal(HttpStatusCode.Created, postResponse.StatusCode);
                }
            }

            using var restartedFactory = new SubscriptionApiFactory(databasePath);
            using var restartedClient = restartedFactory.CreateClient();
            using var getResponse = await restartedClient.GetAsync("/api/subscriptions");

            Assert.Equal(HttpStatusCode.OK, getResponse.StatusCode);
            using var body = JsonDocument.Parse(await getResponse.Content.ReadAsStringAsync());
            var savedUrls = body.RootElement.EnumerateArray()
                .Select(subscription => subscription.GetProperty("url").GetString())
                .ToArray();

            Assert.Equal(urls, savedUrls);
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
