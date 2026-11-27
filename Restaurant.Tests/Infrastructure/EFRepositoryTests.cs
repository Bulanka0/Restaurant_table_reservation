using Microsoft.EntityFrameworkCore;
using Restaurant.Domain.Entities;
using Restaurant.Infrastructure.EntityFramework.Data;
using Restaurant.Infrastructure.EntityFramework.RepositoriesEF;
using Restaurant.Tests.TestHelpers;
using Restaurant.ValueObjects;
using Xunit;

namespace Restaurant.Tests.Infrastructure;

public class EFRepositoryTests
{
    [Fact]
    public async Task AddAndGetAll_Works()
    {
        using var context = TestDbContextFactory.Create();
        var repository = new EFRepository<Client, Guid>(context);
        var client = TestData.CreateClient();

        var added = await repository.AddAsync(client, CancellationToken.None);
        var all = await repository.GetAllAsync(CancellationToken.None);

        Assert.Same(client, added);
        Assert.Single(all);
        Assert.Equal(client.Id, all[0].Id);
    }

    [Fact]
    public async Task GetAllAsync_WithAsNoTracking_ReturnsEntities()
    {
        using var context = TestDbContextFactory.Create();
        var repository = new EFRepository<Client, Guid>(context);
        await repository.AddAsync(TestData.CreateClient(), CancellationToken.None);

        var all = await repository.GetAllAsync(CancellationToken.None, asNoTracking: true);

        Assert.Single(all);
    }

    [Fact]
    public async Task GetByIdAsync_WhenFound_ReturnsEntity()
    {
        using var context = TestDbContextFactory.Create();
        var repository = new EFRepository<Client, Guid>(context);
        var client = TestData.CreateClient();
        await repository.AddAsync(client, CancellationToken.None);

        var found = await repository.GetByIdAsync(client.Id, CancellationToken.None);

        Assert.NotNull(found);
        Assert.Equal(client.Id, found.Id);
    }

    [Fact]
    public async Task GetByIdAsync_WhenNotFound_ReturnsNull()
    {
        using var context = TestDbContextFactory.Create();
        var repository = new EFRepository<Client, Guid>(context);

        var found = await repository.GetByIdAsync(Guid.NewGuid(), CancellationToken.None);

        Assert.Null(found);
    }

    [Fact]
    public async Task AddAsync_WhenEntityIsNull_Throws()
    {
        using var context = TestDbContextFactory.Create();
        var repository = new EFRepository<Client, Guid>(context);

        await Assert.ThrowsAsync<ArgumentNullException>(
            () => repository.AddAsync(null!, CancellationToken.None));
    }

    [Fact]
    public async Task UpdateAsync_UpdatesEntity()
    {
        using var context = TestDbContextFactory.Create();
        var repository = new EFRepository<Client, Guid>(context);
        var client = TestData.CreateClient();
        await repository.AddAsync(client, CancellationToken.None);
        client.ChangeName(new PersonName("Анна Петрова"));

        var updated = await repository.UpdateAsync(client, CancellationToken.None);

        Assert.True(updated);
        Assert.Equal("Анна Петрова", context.Clients.Single().Name.Value);
    }

    [Fact]
    public async Task UpdateAsync_WhenEntityIsNull_Throws()
    {
        using var context = TestDbContextFactory.Create();
        var repository = new EFRepository<Client, Guid>(context);

        await Assert.ThrowsAsync<ArgumentNullException>(
            () => repository.UpdateAsync(null!, CancellationToken.None));
    }

    [Fact]
    public async Task DeleteAsync_ByEntity_RemovesEntity()
    {
        using var context = TestDbContextFactory.Create();
        var repository = new EFRepository<Client, Guid>(context);
        var client = TestData.CreateClient();
        await repository.AddAsync(client, CancellationToken.None);

        var deleted = await repository.DeleteAsync(client, CancellationToken.None);

        Assert.True(deleted);
        Assert.Empty(context.Clients);
    }

    [Fact]
    public async Task DeleteAsync_ById_RemovesEntity()
    {
        using var context = TestDbContextFactory.Create();
        var repository = new EFRepository<Client, Guid>(context);
        var client = TestData.CreateClient();
        await repository.AddAsync(client, CancellationToken.None);

        var deleted = await repository.DeleteAsync(client.Id, CancellationToken.None);

        Assert.True(deleted);
        Assert.Empty(context.Clients);
    }

    [Fact]
    public async Task DeleteAsync_ById_WhenNotFound_ReturnsFalse()
    {
        using var context = TestDbContextFactory.Create();
        var repository = new EFRepository<Client, Guid>(context);

        var deleted = await repository.DeleteAsync(Guid.NewGuid(), CancellationToken.None);

        Assert.False(deleted);
    }

    [Fact]
    public async Task DeleteAsync_WhenEntityIsNull_Throws()
    {
        using var context = TestDbContextFactory.Create();
        var repository = new EFRepository<Client, Guid>(context);

        await Assert.ThrowsAsync<ArgumentNullException>(
            () => repository.DeleteAsync((Client)null!, CancellationToken.None));
    }

    [Fact]
    public async Task AddAsync_WhenSaveChangesReturnsZero_ReturnsNull()
    {
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase($"restaurant-tests-{Guid.NewGuid()}")
            .Options;
        using var context = new ZeroSaveDbContext(options);
        var repository = new EFRepository<Client, Guid>(context);

        var added = await repository.AddAsync(TestData.CreateClient(), CancellationToken.None);

        Assert.Null(added);
    }

    private sealed class ZeroSaveDbContext(DbContextOptions<ApplicationDbContext> options)
        : ApplicationDbContext(options)
    {
        public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
            => Task.FromResult(0);

        protected override void OnModelCreating(ModelBuilder modelBuilder)
            => modelBuilder.ApplyConfigurationsFromAssembly(typeof(ApplicationDbContext).Assembly);
    }
}
