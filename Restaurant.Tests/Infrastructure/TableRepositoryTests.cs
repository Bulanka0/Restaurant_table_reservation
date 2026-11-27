using Restaurant.Infrastructure.EntityFramework.RepositoriesEF;
using Restaurant.Tests.TestHelpers;
using Xunit;

namespace Restaurant.Tests.Infrastructure;

public class TableRepositoryTests
{
    [Fact]
    public async Task GetAvailableTablesAsync_ReturnsOnlyAvailableTables()
    {
        using var context = TestDbContextFactory.Create();
        var repository = new TableRepository(context);
        var available = TestData.CreateTable(id: 1, number: 1);
        var unavailable = TestData.CreateTable(id: 2, number: 2);
        unavailable.MakeUnavailable();
        context.Tables.AddRange(available, unavailable);
        await context.SaveChangesAsync();

        var tables = await repository.GetAvailableTablesAsync(CancellationToken.None);

        var table = Assert.Single(tables);
        Assert.Equal(available.Id, table.Id);
    }

    [Fact]
    public async Task GetTablesBySeatsAsync_ReturnsTablesWithEnoughSeats()
    {
        using var context = TestDbContextFactory.Create();
        var repository = new TableRepository(context);
        var small = TestData.CreateTable(id: 1, number: 1, seats: 2);
        var large = TestData.CreateTable(id: 2, number: 2, seats: 6);
        context.Tables.AddRange(small, large);
        await context.SaveChangesAsync();

        var tables = await repository.GetTablesBySeatsAsync(4, CancellationToken.None);

        var table = Assert.Single(tables);
        Assert.Equal(large.Id, table.Id);
    }

    [Fact]
    public async Task GetAvailableTablesAsync_WhenNoTables_ReturnsEmpty()
    {
        using var context = TestDbContextFactory.Create();
        var repository = new TableRepository(context);

        var tables = await repository.GetAvailableTablesAsync(CancellationToken.None);

        Assert.Empty(tables);
    }

    [Fact]
    public async Task GetTablesBySeatsAsync_WhenNoTablesMatch_ReturnsEmpty()
    {
        using var context = TestDbContextFactory.Create();
        var repository = new TableRepository(context);
        context.Tables.Add(TestData.CreateTable(seats: 2));
        await context.SaveChangesAsync();

        var tables = await repository.GetTablesBySeatsAsync(4, CancellationToken.None);

        Assert.Empty(tables);
    }
}
