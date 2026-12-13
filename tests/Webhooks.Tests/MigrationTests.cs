using Microsoft.EntityFrameworkCore;
using Webhooks.Infrastructure.Persistence;

namespace Webhooks.Tests;

public class MigrationTests
{
    [Fact]
    public void Model_has_no_changes_missing_from_the_migrations()
    {
        // Only the model is compared with the last snapshot; no database connection is opened.
        var options = new DbContextOptionsBuilder<WebhooksDbContext>()
            .UseNpgsql("Host=unused")
            .UseSnakeCaseNamingConvention()
            .Options;
        using var context = new WebhooksDbContext(options);

        Assert.False(context.Database.HasPendingModelChanges());
    }
}
