namespace RSSFeedReader.Api.Data;

public static class DatabasePathProvider
{
    private const string DatabasePathConfigurationKey = "Database:Path";

    public static string GetDatabasePath(IConfiguration configuration)
    {
        var configuredPath = configuration[DatabasePathConfigurationKey];
        var databasePath = string.IsNullOrWhiteSpace(configuredPath)
            ? GetDefaultDatabasePath()
            : GetConfiguredDatabasePath(configuredPath);

        var directory = Path.GetDirectoryName(databasePath);
        if (string.IsNullOrWhiteSpace(directory))
        {
            throw new InvalidOperationException("The SQLite database path must include a directory.");
        }

        Directory.CreateDirectory(directory);
        return databasePath;
    }

    private static string GetDefaultDatabasePath()
    {
        var localApplicationData = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
        if (string.IsNullOrWhiteSpace(localApplicationData))
        {
            throw new InvalidOperationException("The local application-data directory is unavailable.");
        }

        return Path.Combine(localApplicationData, "RSSFeedReader", "subscriptions.db");
    }

    private static string GetConfiguredDatabasePath(string configuredPath)
    {
        if (!Path.IsPathRooted(configuredPath))
        {
            throw new InvalidOperationException("Database:Path must be an absolute path.");
        }

        return Path.GetFullPath(configuredPath);
    }
}
