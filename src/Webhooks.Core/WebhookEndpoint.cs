namespace Webhooks.Core;

/// <summary>A subscriber URL that receives webhooks.</summary>
public sealed class WebhookEndpoint
{
    public Guid Id { get; init; } = Guid.CreateVersion7();

    public required Uri Url { get; set; }

    /// <summary>Shared secret used to sign requests sent to this endpoint.</summary>
    public required string Secret { get; set; }

    public required DateTimeOffset CreatedAt { get; init; }
}
