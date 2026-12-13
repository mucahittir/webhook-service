namespace Webhooks.Core;

/// <summary>The outcome of a single HTTP request. Never updated after it is written.</summary>
public sealed class DeliveryAttempt
{
    public Guid Id { get; init; } = Guid.CreateVersion7();

    public required Guid DeliveryId { get; init; }

    public required DateTimeOffset AttemptedAt { get; init; }

    /// <summary>HTTP status code; null when no response was received.</summary>
    public int? StatusCode { get; init; }

    public string? Error { get; init; }

    public required int DurationMs { get; init; }
}
