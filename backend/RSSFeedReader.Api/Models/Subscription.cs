namespace RSSFeedReader.Api.Models;

public sealed class Subscription
{
    public int Id { get; set; }

    public required string Url { get; set; }
}
