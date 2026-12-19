using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.Configuration;

namespace RSSFeedReader.Api.Tests.Integration;

public sealed class SubscriptionApiFactory(string databasePath) : WebApplicationFactory<Program>
{
    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Development");
        builder.UseSetting("Database:Path", databasePath);
        builder.UseSetting("AllowedOrigins:0", "http://localhost:5213");
        builder.UseSetting("AllowedOrigins:1", "https://localhost:7025");
        builder.ConfigureAppConfiguration((_, configuration) =>
        {
            var settings = new Dictionary<string, string?>
            {
                ["Database:Path"] = databasePath,
                ["AllowedOrigins:0"] = "http://localhost:5213",
                ["AllowedOrigins:1"] = "https://localhost:7025"
            };

            configuration.AddInMemoryCollection(settings);
        });
    }
}
