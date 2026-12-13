namespace Webhooks.Core;

/// <summary>States that an endpoint wants to receive one event type.</summary>
public sealed class Subscription
{
    public Guid Id { get; init; } = Guid.CreateVersion7();

    public required Guid EndpointId { get; init; }

    public required string EventType { get; init; }
}
