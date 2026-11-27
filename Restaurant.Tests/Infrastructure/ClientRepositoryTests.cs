using Restaurant.Infrastructure.EntityFramework.RepositoriesEF;
using Restaurant.Tests.TestHelpers;
using Xunit;

namespace Restaurant.Tests.Infrastructure;

public class ClientRepositoryTests
{
    [Fact]
    public async Task GetByPhoneAsync_WhenFound_ReturnsClient()
    {
        using var context = TestDbContextFactory.Create();
        var repository = new ClientRepository(context);
        var client = TestData.CreateClient();
        await repository.AddAsync(client, CancellationToken.None);

        var found = await repository.GetByPhoneAsync(TestData.ClientPhone, CancellationToken.None);

        Assert.NotNull(found);
        Assert.Equal(client.Id, found.Id);
    }

    [Fact]
    public async Task GetByPhoneAsync_WhenNotFound_ReturnsNull()
    {
        using var context = TestDbContextFactory.Create();
        var repository = new ClientRepository(context);
        await repository.AddAsync(TestData.CreateClient(), CancellationToken.None);

        var found = await repository.GetByPhoneAsync("+79999999999", CancellationToken.None);

        Assert.Null(found);
    }

    [Fact]
    public async Task GetByPhoneAsync_WhenClientsAreEmpty_ReturnsNull()
    {
        using var context = TestDbContextFactory.Create();
        var repository = new ClientRepository(context);

        var found = await repository.GetByPhoneAsync(TestData.ClientPhone, CancellationToken.None);

        Assert.Null(found);
    }
}
