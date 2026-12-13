namespace Webhooks.Core;

/// <summary>Something that happened in the source application.</summary>
public sealed class Event
{
    public Guid Id { get; init; } = Guid.CreateVersion7();

    public required string Type { get; init; }

    /// <summary>JSON document, kept exactly as received.</summary>
    public required string Payload { get; init; }

    public required DateTimeOffset CreatedAt { get; init; }
}
