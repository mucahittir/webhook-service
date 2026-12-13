using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Webhooks.Core;

namespace Webhooks.Infrastructure.Persistence.Configurations;

internal sealed class EventConfiguration : IEntityTypeConfiguration<Event>
{
    public void Configure(EntityTypeBuilder<Event> builder)
    {
        builder.Property(e => e.Type).HasMaxLength(200);

        // "json", not "jsonb": jsonb rewrites whitespace and key order.
        builder.Property(e => e.Payload).HasColumnType("json");
    }
}
