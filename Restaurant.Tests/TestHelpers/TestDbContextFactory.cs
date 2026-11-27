using Microsoft.EntityFrameworkCore;
using Restaurant.Infrastructure.EntityFramework.Data;

namespace Restaurant.Tests.TestHelpers;

internal static class TestDbContextFactory
{
    public static ApplicationDbContext Create()
    {
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase($"restaurant-tests-{Guid.NewGuid()}")
            .Options;

        return new ApplicationDbContext(options);
    }
}
