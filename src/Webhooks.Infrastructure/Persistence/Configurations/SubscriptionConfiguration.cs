using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Webhooks.Core;

namespace Webhooks.Infrastructure.Persistence.Configurations;

internal sealed class SubscriptionConfiguration : IEntityTypeConfiguration<Subscription>
{
    public void Configure(EntityTypeBuilder<Subscription> builder)
    {
        builder.Property(s => s.EventType).HasMaxLength(200);

        builder.HasOne<WebhookEndpoint>()
            .WithMany()
            .HasForeignKey(s => s.EndpointId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasIndex(s => new { s.EndpointId, s.EventType }).IsUnique();
        builder.HasIndex(s => s.EventType);
    }
}
