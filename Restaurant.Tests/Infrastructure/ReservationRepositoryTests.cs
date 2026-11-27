using Microsoft.EntityFrameworkCore;
using Restaurant.Domain.Enums;
using Restaurant.Infrastructure.EntityFramework.RepositoriesEF;
using Restaurant.Tests.TestHelpers;
using Xunit;

namespace Restaurant.Tests.Infrastructure;

public class ReservationRepositoryTests
{
    [Fact]
    public async Task GetAllAsync_IncludesClientAndTable()
    {
        using var context = TestDbContextFactory.Create();
        var repository = new ReservationRepository(context);
        var reservation = TestData.CreateReservation();
        context.Reservations.Add(reservation);
        await context.SaveChangesAsync();

        var reservations = await repository.GetAllAsync(CancellationToken.None, asNoTracking: true);

        var found = Assert.Single(reservations);
        Assert.Equal(reservation.Client.Id, found.Client.Id);
        Assert.Equal(reservation.Table.Id, found.Table.Id);
    }

    [Fact]
    public async Task GetAllAsync_WithoutAsNoTracking_ReturnsReservations()
    {
        using var context = TestDbContextFactory.Create();
        var repository = new ReservationRepository(context);
        context.Reservations.Add(TestData.CreateReservation());
        await context.SaveChangesAsync();

        var reservations = await repository.GetAllAsync(CancellationToken.None, asNoTracking: false);

        Assert.Single(reservations);
    }

    [Fact]
    public async Task GetByIdAsync_IncludesClientAndTable()
    {
        using var context = TestDbContextFactory.Create();
        var repository = new ReservationRepository(context);
        var reservation = TestData.CreateReservation();
        context.Reservations.Add(reservation);
        await context.SaveChangesAsync();

        var found = await repository.GetByIdAsync(reservation.Id, CancellationToken.None);

        Assert.NotNull(found);
        Assert.NotNull(found.Client);
        Assert.NotNull(found.Table);
    }

    [Fact]
    public async Task GetByIdAsync_WhenNotFound_ReturnsNull()
    {
        using var context = TestDbContextFactory.Create();
        var repository = new ReservationRepository(context);

        var found = await repository.GetByIdAsync(Guid.NewGuid(), CancellationToken.None);

        Assert.Null(found);
    }

    [Fact]
    public async Task GetByClientIdAsync_ReturnsOnlyClientReservations()
    {
        using var context = TestDbContextFactory.Create();
        var repository = new ReservationRepository(context);
        var firstClient = TestData.CreateClient();
        var secondClient = TestData.CreateClient("Анна Петрова", "+79007654321");
        var table = TestData.CreateTable();
        context.Clients.AddRange(firstClient, secondClient);
        context.Tables.Add(table);
        context.Reservations.AddRange(
            TestData.CreateReservation(firstClient, table),
            TestData.CreateReservation(secondClient, table, start: TestData.FutureStart.AddDays(1)));
        await context.SaveChangesAsync();

        var reservations = await repository.GetByClientIdAsync(firstClient.Id, CancellationToken.None);

        var found = Assert.Single(reservations);
        Assert.Equal(firstClient.Id, found.Client.Id);
    }

    [Fact]
    public async Task GetByDateAsync_ReturnsReservationsForDate()
    {
        using var context = TestDbContextFactory.Create();
        var repository = new ReservationRepository(context);
        var client = TestData.CreateClient();
        var table = TestData.CreateTable();
        var first = TestData.CreateReservation(client, table);
        var second = TestData.CreateReservation(client, table, start: TestData.FutureStart.AddDays(1));
        context.Clients.Add(client);
        context.Tables.Add(table);
        context.Reservations.AddRange(first, second);
        await context.SaveChangesAsync();

        var reservations = await repository.GetByDateAsync(TestData.FutureStart.Date, CancellationToken.None);
        var empty = await repository.GetByDateAsync(TestData.FutureStart.Date.AddDays(2), CancellationToken.None);

        var found = Assert.Single(reservations);
        Assert.Equal(first.Id, found.Id);
        Assert.Empty(empty);
    }

    [Fact]
    public async Task GetByStatusAsync_ReturnsReservationsWithStatus()
    {
        using var context = TestDbContextFactory.Create();
        var repository = new ReservationRepository(context);
        var client = TestData.CreateClient();
        var table = TestData.CreateTable();
        var confirmed = TestData.CreateReservation(client, table);
        var cancelled = TestData.CreateReservation(client, table, start: TestData.FutureStart.AddDays(1));
        cancelled.Cancel();
        context.Clients.Add(client);
        context.Tables.Add(table);
        context.Reservations.AddRange(confirmed, cancelled);
        await context.SaveChangesAsync();

        var confirmedReservations = await repository.GetByStatusAsync(
            ReservationStatus.Confirmed,
            CancellationToken.None);
        var cancelledReservations = await repository.GetByStatusAsync(
            ReservationStatus.Cancelled,
            CancellationToken.None);

        Assert.Single(confirmedReservations);
        Assert.Single(cancelledReservations);
        Assert.Equal(cancelled.Id, cancelledReservations[0].Id);
    }

    [Fact]
    public async Task GetNoShowCandidatesAsync_ReturnsConfirmedReservationsAfterGracePeriod()
    {
        using var context = TestDbContextFactory.Create();
        var repository = new ReservationRepository(context);
        var now = DateTime.UtcNow;
        var client = TestData.CreateClient();
        var table = TestData.CreateTable();

        var eligible = TestData.CreateReservation(client, table);
        var notEligible = TestData.CreateReservation(client, table);
        var cancelled = TestData.CreateReservation(client, table);
        cancelled.Cancel();

        context.Clients.Add(client);
        context.Tables.Add(table);
        context.Reservations.AddRange(eligible, notEligible, cancelled);

        context.Entry(eligible).Property(reservation => reservation.StartTime).CurrentValue = now.AddMinutes(-20);
        context.Entry(eligible).Property(reservation => reservation.EndTime).CurrentValue = now.AddMinutes(-10);
        context.Entry(notEligible).Property(reservation => reservation.StartTime).CurrentValue = now.AddMinutes(-5);
        context.Entry(notEligible).Property(reservation => reservation.EndTime).CurrentValue = now.AddMinutes(5);
        context.Entry(cancelled).Property(reservation => reservation.StartTime).CurrentValue = now.AddMinutes(-20);
        context.Entry(cancelled).Property(reservation => reservation.EndTime).CurrentValue = now.AddMinutes(-10);

        await context.SaveChangesAsync();

        var candidates = await repository.GetNoShowCandidatesAsync(now, CancellationToken.None);

        var found = Assert.Single(candidates);
        Assert.Equal(eligible.Id, found.Id);
    }

    [Fact]
    public async Task GetNoShowCandidatesAsync_WhenNoReservations_ReturnsEmpty()
    {
        using var context = TestDbContextFactory.Create();
        var repository = new ReservationRepository(context);

        var candidates = await repository.GetNoShowCandidatesAsync(DateTime.UtcNow, CancellationToken.None);

        Assert.Empty(candidates);
    }
}
