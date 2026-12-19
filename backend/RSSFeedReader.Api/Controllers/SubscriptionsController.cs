using Microsoft.AspNetCore.Mvc;
using RSSFeedReader.Api.Dtos;
using RSSFeedReader.Api.Services;

namespace RSSFeedReader.Api.Controllers;

[ApiController]
[Route("api/subscriptions")]
public sealed class SubscriptionsController(SubscriptionService subscriptionService) : ControllerBase
{
    [HttpGet]
    [ProducesResponseType<IReadOnlyList<SubscriptionResponse>>(StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<SubscriptionResponse>>> GetAll(
        CancellationToken cancellationToken)
    {
        var subscriptions = await subscriptionService.GetAllAsync(cancellationToken);
        return Ok(subscriptions);
    }

    [HttpPost]
    [ProducesResponseType<SubscriptionResponse>(StatusCodes.Status201Created)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<SubscriptionResponse>> Add(
        [FromBody] AddSubscriptionRequest request,
        CancellationToken cancellationToken)
    {
        var result = await subscriptionService.AddAsync(request.Url, cancellationToken);

        return result.Status switch
        {
            AddSubscriptionStatus.Added when result.Subscription is not null =>
                StatusCode(StatusCodes.Status201Created, result.Subscription),
            AddSubscriptionStatus.Added =>
                throw new InvalidOperationException("The add operation did not return a subscription."),
            AddSubscriptionStatus.Invalid =>
                BadRequest(new ProblemDetails
                {
                    Title = "Invalid subscription",
                    Status = StatusCodes.Status400BadRequest,
                    Detail = "Enter a feed URL."
                }),
            AddSubscriptionStatus.Duplicate =>
                Conflict(new ProblemDetails
                {
                    Title = "Duplicate subscription",
                    Status = StatusCodes.Status409Conflict,
                    Detail = "This feed URL is already subscribed."
                }),
            _ => throw new InvalidOperationException("The subscription service returned an unknown status.")
        };
    }
}
