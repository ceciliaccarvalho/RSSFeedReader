using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using RSSFeedReader.Api.Data;
using RSSFeedReader.Api.Dtos;
using RSSFeedReader.Api.Models;

namespace RSSFeedReader.Api.Services;

public enum AddSubscriptionStatus
{
    Added,
    Invalid,
    Duplicate
}

public sealed record AddSubscriptionResult(
    AddSubscriptionStatus Status,
    SubscriptionResponse? Subscription);

public sealed class SubscriptionService(SubscriptionDbContext database)
{
    public async Task<IReadOnlyList<SubscriptionResponse>> GetAllAsync(
        CancellationToken cancellationToken = default)
    {
        return await database.Subscriptions
            .AsNoTracking()
            .OrderBy(subscription => subscription.Id)
            .Select(subscription => new SubscriptionResponse(subscription.Id, subscription.Url))
            .ToListAsync(cancellationToken);
    }

    public async Task<AddSubscriptionResult> AddAsync(
        string? url,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(url))
        {
            return new AddSubscriptionResult(AddSubscriptionStatus.Invalid, null);
        }

        var storedUrl = url.Trim();
        if (await database.Subscriptions.AnyAsync(
                subscription => subscription.Url == storedUrl,
                cancellationToken))
        {
            return new AddSubscriptionResult(AddSubscriptionStatus.Duplicate, null);
        }

        var subscription = new Subscription { Url = storedUrl };
        database.Subscriptions.Add(subscription);

        try
        {
            await database.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateException exception) when (IsUrlUniquenessViolation(exception))
        {
            database.Entry(subscription).State = EntityState.Detached;
            return new AddSubscriptionResult(AddSubscriptionStatus.Duplicate, null);
        }

        return new AddSubscriptionResult(
            AddSubscriptionStatus.Added,
            new SubscriptionResponse(subscription.Id, subscription.Url));
    }

    private static bool IsUrlUniquenessViolation(DbUpdateException exception)
    {
        return exception.InnerException is SqliteException
        {
            SqliteErrorCode: 19,
            SqliteExtendedErrorCode: 2067
        };
    }
}
