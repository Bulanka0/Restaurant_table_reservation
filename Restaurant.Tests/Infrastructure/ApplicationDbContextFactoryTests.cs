using Restaurant.Infrastructure.EntityFramework.Data;
using Xunit;

namespace Restaurant.Tests.Infrastructure;

public class ApplicationDbContextFactoryTests
{
    [Fact]
    public void CreateDbContext_ReturnsContext()
    {
        var factory = new ApplicationDbContextFactory();

        using var context = factory.CreateDbContext([]);

        Assert.NotNull(context);
        Assert.Equal("Restaurant.Infrastructure.EntityFramework", context.GetType().Assembly.GetName().Name);
    }
}
