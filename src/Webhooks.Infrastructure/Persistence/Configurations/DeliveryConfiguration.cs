using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Webhooks.Core;

namespace Webhooks.Infrastructure.Persistence.Configurations;

internal sealed class DeliveryConfiguration : IEntityTypeConfiguration<Delivery>
{
    public void Configure(EntityTypeBuilder<Delivery> builder)
    {
        builder.Property(d => d.Status)
            .HasConversion(
                status => status.ToString().ToLowerInvariant(),
                value => Enum.Parse<DeliveryStatus>(value, true))
            .HasMaxLength(20);

        builder.ToTable(t => t.HasCheckConstraint(
            "ck_deliveries_status",
            "status IN ('pending', 'succeeded', 'dead')"));

        builder.HasOne<Event>()
            .WithMany()
            .HasForeignKey(d => d.EventId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne<WebhookEndpoint>()
            .WithMany()
            .HasForeignKey(d => d.EndpointId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(d => new { d.EventId, d.EndpointId }).IsUnique();

        // The queue query only ever looks at pending rows, so only those are indexed.
        builder.HasIndex(d => d.NextAttemptAt).HasFilter("status = 'pending'");
    }
}
