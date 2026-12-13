namespace Webhooks.Core;

/// <summary>The job of getting one event to one endpoint. Holds the current state only.</summary>
public sealed class Delivery
{
    public Guid Id { get; init; } = Guid.CreateVersion7();

    public required Guid EventId { get; init; }

    public required Guid EndpointId { get; init; }

    public DeliveryStatus Status { get; set; } = DeliveryStatus.Pending;

    public int AttemptCount { get; set; }

    /// <summary>When the next attempt is due; null once no further attempt will be made.</summary>
    public required DateTimeOffset? NextAttemptAt { get; set; }

    public required DateTimeOffset CreatedAt { get; init; }
}
