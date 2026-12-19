using System.Net;
using System.Net.Http.Json;
using RSSFeedReader.UI.Models;

namespace RSSFeedReader.UI.Services;

public sealed class SubscriptionApiClient(HttpClient httpClient)
{
    public async Task<IReadOnlyList<SubscriptionDto>> GetAllAsync(
        CancellationToken cancellationToken = default)
    {
        using var response = await httpClient.GetAsync("subscriptions", cancellationToken);
        if (response.StatusCode != HttpStatusCode.OK)
        {
            response.EnsureSuccessStatusCode();
            throw new InvalidOperationException(
                $"Unexpected response status: {(int)response.StatusCode}.");
        }

        return await response.Content.ReadFromJsonAsync<List<SubscriptionDto>>(
                   cancellationToken: cancellationToken)
               ?? throw new InvalidOperationException("The subscription API returned an empty response.");
    }

    public async Task<SubscriptionDto> AddAsync(
        string url,
        CancellationToken cancellationToken = default)
    {
        using var response = await httpClient.PostAsJsonAsync(
            "subscriptions",
            new AddSubscriptionRequest(url),
            cancellationToken);

        if (response.StatusCode == HttpStatusCode.BadRequest)
        {
            throw new SubscriptionApiException(response.StatusCode, "Enter a feed URL.");
        }

        if (response.StatusCode == HttpStatusCode.Conflict)
        {
            throw new SubscriptionApiException(
                response.StatusCode,
                "This feed URL is already subscribed.");
        }

        if (response.StatusCode != HttpStatusCode.Created)
        {
            response.EnsureSuccessStatusCode();
            throw new InvalidOperationException(
                $"Unexpected response status: {(int)response.StatusCode}.");
        }

        return await response.Content.ReadFromJsonAsync<SubscriptionDto>(
                   cancellationToken: cancellationToken)
               ?? throw new InvalidOperationException("The subscription API returned an empty response.");
    }
}

public sealed class SubscriptionApiException : Exception
{
    public SubscriptionApiException(HttpStatusCode statusCode, string message)
        : base(message)
    {
        StatusCode = statusCode;
    }

    public HttpStatusCode StatusCode { get; }
}
