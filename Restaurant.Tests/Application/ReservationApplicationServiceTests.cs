using AutoMapper;
using Moq;
using Restaurant.Application.Models.Reservation;
using Restaurant.Application.Services;
using Restaurant.Domain.Entities;
using Restaurant.Domain.Enums;
using Restaurant.Domain.Exceptions;
using Restaurant.Domain.Repositories.Abstractions;
using Restaurant.Domain.Services;
using Restaurant.Tests.TestHelpers;
using Xunit;

namespace Restaurant.Tests.Application;

public class ReservationApplicationServiceTests
{
    private readonly Mock<IReservationRepository> _reservationRepository = new();
    private readonly Mock<IClientRepository> _clientRepository = new();
    private readonly Mock<ITableRepository> _tableRepository = new();
    private readonly IMapper _mapper = MapperFactory.Create();

    private ReservationApplicationService CreateService()
        => new(
            _reservationRepository.Object,
            _clientRepository.Object,
            _tableRepository.Object,
            new ReservationService(),
            _mapper);

    [Fact]
    public async Task GetModelsAsync_ReturnsMappedReservations()
    {
        var reservation = TestData.CreateReservation();
        _reservationRepository
            .Setup(repository => repository.GetAllAsync(It.IsAny<CancellationToken>(), true))
            .ReturnsAsync([reservation]);

        var models = await CreateService().GetModelsAsync();

        var model = Assert.Single(models);
        Assert.Equal(reservation.Id, model.Id);
        Assert.Equal(reservation.Client.Id, model.ClientId);
        Assert.Equal(reservation.Table.Id, model.TableId);
        Assert.Equal(nameof(ReservationStatus.Confirmed), model.Status);
    }

    [Fact]
    public async Task GetModelByIdAsync_WhenFound_ReturnsModel()
    {
        var reservation = TestData.CreateReservation();
        _reservationRepository
            .Setup(repository => repository.GetByIdAsync(reservation.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(reservation);

        var model = await CreateService().GetModelByIdAsync(reservation.Id);

        Assert.NotNull(model);
        Assert.Equal(reservation.Id, model.Id);
    }

    [Fact]
    public async Task GetModelByIdAsync_WhenNotFound_ReturnsNull()
    {
        _reservationRepository
            .Setup(repository => repository.GetByIdAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((Reservation?)null);

        var model = await CreateService().GetModelByIdAsync(Guid.NewGuid());

        Assert.Null(model);
    }

    [Fact]
    public async Task GetModelsByClientIdAsync_ReturnsMappedReservations()
    {
        var reservation = TestData.CreateReservation();
        _reservationRepository
            .Setup(repository => repository.GetByClientIdAsync(
                reservation.Client.Id,
                It.IsAny<CancellationToken>()))
            .ReturnsAsync([reservation]);

        var models = await CreateService().GetModelsByClientIdAsync(reservation.Client.Id);

        Assert.Single(models);
    }

    [Fact]
    public async Task CreateModelAsync_WithValidData_AddsReservation()
    {
        var client = TestData.CreateClient();
        var table = TestData.CreateTable();
        var start = TestData.FutureStart;
        var model = new CreateReservationModel(client.Id, table.Id, start, start.AddHours(2), 2);

        _clientRepository
            .Setup(repository => repository.GetByIdAsync(client.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(client);
        _tableRepository
            .Setup(repository => repository.GetByIdAsync(table.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(table);
        _reservationRepository
            .Setup(repository => repository.GetByDateAsync(start.Date, It.IsAny<CancellationToken>()))
            .ReturnsAsync([]);
        _reservationRepository
            .Setup(repository => repository.AddAsync(It.IsAny<Reservation>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((Reservation reservation, CancellationToken _) => reservation);

        var result = await CreateService().CreateModelAsync(model);

        Assert.NotNull(result);
        Assert.Equal(client.Id, result.ClientId);
        Assert.Equal(table.Id, result.TableId);
        Assert.Equal(nameof(ReservationStatus.Confirmed), result.Status);
        _reservationRepository.Verify(
            repository => repository.AddAsync(It.IsAny<Reservation>(), It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Fact]
    public async Task CreateModelAsync_WhenAddReturnsNull_ReturnsNull()
    {
        var client = TestData.CreateClient();
        var table = TestData.CreateTable();
        var start = TestData.FutureStart;
        _clientRepository
            .Setup(repository => repository.GetByIdAsync(client.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(client);
        _tableRepository
            .Setup(repository => repository.GetByIdAsync(table.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(table);
        _reservationRepository
            .Setup(repository => repository.GetByDateAsync(start.Date, It.IsAny<CancellationToken>()))
            .ReturnsAsync([]);
        _reservationRepository
            .Setup(repository => repository.AddAsync(It.IsAny<Reservation>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((Reservation?)null);

        var result = await CreateService().CreateModelAsync(
            new(client.Id, table.Id, start, start.AddHours(2), 2));

        Assert.Null(result);
    }

    [Fact]
    public async Task CreateModelAsync_WhenClientNotFound_ReturnsNull()
    {
        var table = TestData.CreateTable();
        var start = TestData.FutureStart;
        _clientRepository
            .Setup(repository => repository.GetByIdAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((Client?)null);

        var result = await CreateService().CreateModelAsync(
            new(Guid.NewGuid(), table.Id, start, start.AddHours(1), 2));

        Assert.Null(result);
        _tableRepository.Verify(
            repository => repository.GetByIdAsync(It.IsAny<int>(), It.IsAny<CancellationToken>()),
            Times.Never);
    }

    [Fact]
    public async Task CreateModelAsync_WhenTableNotFound_ReturnsNull()
    {
        var client = TestData.CreateClient();
        var start = TestData.FutureStart;
        _clientRepository
            .Setup(repository => repository.GetByIdAsync(client.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(client);
        _tableRepository
            .Setup(repository => repository.GetByIdAsync(It.IsAny<int>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((Table?)null);

        var result = await CreateService().CreateModelAsync(
            new(client.Id, 99, start, start.AddHours(1), 2));

        Assert.Null(result);
    }

    [Fact]
    public async Task CreateModelAsync_WhenTableIsAlreadyBooked_ReturnsNull()
    {
        var client = TestData.CreateClient();
        var table = TestData.CreateTable();
        var start = TestData.FutureStart;
        _clientRepository
            .Setup(repository => repository.GetByIdAsync(client.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(client);
        _tableRepository
            .Setup(repository => repository.GetByIdAsync(table.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(table);
        _reservationRepository
            .Setup(repository => repository.GetByDateAsync(start.Date, It.IsAny<CancellationToken>()))
            .ReturnsAsync([TestData.CreateReservation(table: table, start: start)]);

        var result = await CreateService().CreateModelAsync(
            new(client.Id, table.Id, start, start.AddHours(2), 2));

        Assert.Null(result);
        _reservationRepository.Verify(
            repository => repository.AddAsync(It.IsAny<Reservation>(), It.IsAny<CancellationToken>()),
            Times.Never);
    }

    [Fact]
    public async Task CreateModelAsync_WhenDomainValidationFails_Throws()
    {
        var client = TestData.CreateClient();
        var table = TestData.CreateTable();
        table.MakeUnavailable();
        var start = TestData.FutureStart;
        _clientRepository
            .Setup(repository => repository.GetByIdAsync(client.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(client);
        _tableRepository
            .Setup(repository => repository.GetByIdAsync(table.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(table);
        _reservationRepository
            .Setup(repository => repository.GetByDateAsync(start.Date, It.IsAny<CancellationToken>()))
            .ReturnsAsync([]);

        await Assert.ThrowsAsync<TableNotAvailableException>(
            () => CreateService().CreateModelAsync(
                new(client.Id, table.Id, start, start.AddHours(2), 2)));
    }

    [Fact]
    public async Task CreateModelAsync_WhenModelIsNull_Throws()
    {
        await Assert.ThrowsAsync<ArgumentNullException>(
            () => CreateService().CreateModelAsync(null!));
    }

    [Fact]
    public async Task CancelModelAsync_WhenReservationExists_CancelsIt()
    {
        var reservation = TestData.CreateReservation();
        _reservationRepository
            .Setup(repository => repository.GetByIdAsync(reservation.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(reservation);
        _reservationRepository
            .Setup(repository => repository.UpdateAsync(reservation, It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);

        var result = await CreateService().CancelModelAsync(reservation.Id);

        Assert.True(result);
        Assert.Equal(ReservationStatus.Cancelled, reservation.Status);
    }

    [Fact]
    public async Task CancelModelAsync_WhenReservationNotFound_ReturnsFalse()
    {
        _reservationRepository
            .Setup(repository => repository.GetByIdAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((Reservation?)null);

        var result = await CreateService().CancelModelAsync(Guid.NewGuid());

        Assert.False(result);
    }

    [Fact]
    public async Task CancelModelAsync_WhenUpdateFails_ReturnsFalse()
    {
        var reservation = TestData.CreateReservation();
        _reservationRepository
            .Setup(repository => repository.GetByIdAsync(reservation.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(reservation);
        _reservationRepository
            .Setup(repository => repository.UpdateAsync(reservation, It.IsAny<CancellationToken>()))
            .ReturnsAsync(false);

        var result = await CreateService().CancelModelAsync(reservation.Id);

        Assert.False(result);
    }

    [Fact]
    public async Task CancelModelAsync_WhenAlreadyCancelled_Throws()
    {
        var reservation = TestData.CreateReservation();
        reservation.Cancel();
        _reservationRepository
            .Setup(repository => repository.GetByIdAsync(reservation.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(reservation);

        await Assert.ThrowsAsync<ReservationAlreadyCancelledException>(
            () => CreateService().CancelModelAsync(reservation.Id));
    }

    [Fact]
    public async Task TransferModelAsync_WithValidData_TransfersReservation()
    {
        var reservation = TestData.CreateReservation();
        var newTable = TestData.CreateTable(id: 2, number: 6, seats: 2);
        var newStart = reservation.StartTime.AddDays(1).Date.AddHours(18);

        _reservationRepository
            .Setup(repository => repository.GetByIdAsync(reservation.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(reservation);
        _tableRepository
            .Setup(repository => repository.GetByIdAsync(newTable.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(newTable);
        _reservationRepository
            .Setup(repository => repository.GetByDateAsync(newStart.Date, It.IsAny<CancellationToken>()))
            .ReturnsAsync([reservation]);
        _reservationRepository
            .Setup(repository => repository.UpdateAsync(reservation, It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);

        var result = await CreateService().TransferModelAsync(
            new(reservation.Id, newTable.Id, newStart, newStart.AddHours(1), 2));

        Assert.True(result);
        Assert.Equal(newTable, reservation.Table);
        Assert.Equal(newStart, reservation.StartTime);
    }

    [Fact]
    public async Task TransferModelAsync_WhenReservationNotFound_ReturnsFalse()
    {
        _reservationRepository
            .Setup(repository => repository.GetByIdAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((Reservation?)null);

        var result = await CreateService().TransferModelAsync(
            new(Guid.NewGuid(), 1, TestData.FutureStart, TestData.FutureStart.AddHours(1), 2));

        Assert.False(result);
        _tableRepository.Verify(
            repository => repository.GetByIdAsync(It.IsAny<int>(), It.IsAny<CancellationToken>()),
            Times.Never);
    }

    [Fact]
    public async Task TransferModelAsync_WhenNewTableNotFound_ReturnsFalse()
    {
        var reservation = TestData.CreateReservation();
        _reservationRepository
            .Setup(repository => repository.GetByIdAsync(reservation.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(reservation);
        _tableRepository
            .Setup(repository => repository.GetByIdAsync(It.IsAny<int>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((Table?)null);

        var result = await CreateService().TransferModelAsync(
            new(reservation.Id, 99, TestData.FutureStart, TestData.FutureStart.AddHours(1), 2));

        Assert.False(result);
    }

    [Fact]
    public async Task TransferModelAsync_WhenNewTableIsBooked_ReturnsFalse()
    {
        var reservation = TestData.CreateReservation();
        var newTable = TestData.CreateTable(id: 2, number: 6);
        var newStart = TestData.FutureStart.Date.AddHours(18);
        _reservationRepository
            .Setup(repository => repository.GetByIdAsync(reservation.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(reservation);
        _tableRepository
            .Setup(repository => repository.GetByIdAsync(newTable.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(newTable);
        _reservationRepository
            .Setup(repository => repository.GetByDateAsync(newStart.Date, It.IsAny<CancellationToken>()))
            .ReturnsAsync([TestData.CreateReservation(table: newTable, start: newStart)]);

        var result = await CreateService().TransferModelAsync(
            new(reservation.Id, newTable.Id, newStart, newStart.AddHours(1), 2));

        Assert.False(result);
        _reservationRepository.Verify(
            repository => repository.UpdateAsync(It.IsAny<Reservation>(), It.IsAny<CancellationToken>()),
            Times.Never);
    }

    [Fact]
    public async Task TransferModelAsync_WhenUpdateFails_ReturnsFalse()
    {
        var reservation = TestData.CreateReservation();
        var newTable = TestData.CreateTable(id: 2, number: 6, seats: 2);
        var newStart = TestData.FutureStart.Date.AddHours(18);
        _reservationRepository
            .Setup(repository => repository.GetByIdAsync(reservation.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(reservation);
        _tableRepository
            .Setup(repository => repository.GetByIdAsync(newTable.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(newTable);
        _reservationRepository
            .Setup(repository => repository.GetByDateAsync(newStart.Date, It.IsAny<CancellationToken>()))
            .ReturnsAsync([reservation]);
        _reservationRepository
            .Setup(repository => repository.UpdateAsync(reservation, It.IsAny<CancellationToken>()))
            .ReturnsAsync(false);

        var result = await CreateService().TransferModelAsync(
            new(reservation.Id, newTable.Id, newStart, newStart.AddHours(1), 2));

        Assert.False(result);
    }

    [Fact]
    public async Task TransferModelAsync_WhenDomainValidationFails_Throws()
    {
        var reservation = TestData.CreateReservation();
        var newTable = TestData.CreateTable(id: 2, number: 6);
        newTable.MakeUnavailable();
        var newStart = TestData.FutureStart.Date.AddHours(18);
        _reservationRepository
            .Setup(repository => repository.GetByIdAsync(reservation.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(reservation);
        _tableRepository
            .Setup(repository => repository.GetByIdAsync(newTable.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(newTable);
        _reservationRepository
            .Setup(repository => repository.GetByDateAsync(newStart.Date, It.IsAny<CancellationToken>()))
            .ReturnsAsync([]);

        await Assert.ThrowsAsync<TableNotAvailableException>(
            () => CreateService().TransferModelAsync(
                new(reservation.Id, newTable.Id, newStart, newStart.AddHours(1), 2)));
    }

    [Fact]
    public async Task TransferModelAsync_WhenModelIsNull_Throws()
    {
        await Assert.ThrowsAsync<ArgumentNullException>(
            () => CreateService().TransferModelAsync(null!));
    }

    [Fact]
    public async Task ExpireNoShowModelsAsync_ExpiresCandidates()
    {
        var first = TestData.CreateReservation();
        var second = TestData.CreateReservation();
        var now = first.StartTime.AddMinutes(20);
        _reservationRepository
            .Setup(repository => repository.GetNoShowCandidatesAsync(now, It.IsAny<CancellationToken>()))
            .ReturnsAsync([first, second]);
        _reservationRepository
            .Setup(repository => repository.UpdateAsync(It.IsAny<Reservation>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);

        var count = await CreateService().ExpireNoShowModelsAsync(now);

        Assert.Equal(2, count);
        Assert.Equal(ReservationStatus.Expired, first.Status);
        Assert.Equal(ReservationStatus.Expired, second.Status);
    }

    [Fact]
    public async Task ExpireNoShowModelsAsync_CountsOnlySuccessfulUpdates()
    {
        var first = TestData.CreateReservation();
        var second = TestData.CreateReservation();
        var now = first.StartTime.AddMinutes(20);
        _reservationRepository
            .Setup(repository => repository.GetNoShowCandidatesAsync(now, It.IsAny<CancellationToken>()))
            .ReturnsAsync([first, second]);
        _reservationRepository
            .Setup(repository => repository.UpdateAsync(first, It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);
        _reservationRepository
            .Setup(repository => repository.UpdateAsync(second, It.IsAny<CancellationToken>()))
            .ReturnsAsync(false);

        var count = await CreateService().ExpireNoShowModelsAsync(now);

        Assert.Equal(1, count);
        Assert.Equal(ReservationStatus.Expired, first.Status);
        Assert.Equal(ReservationStatus.Expired, second.Status);
    }

    [Fact]
    public async Task ExpireNoShowModelsAsync_WhenNoCandidates_ReturnsZero()
    {
        var now = DateTime.UtcNow;
        _reservationRepository
            .Setup(repository => repository.GetNoShowCandidatesAsync(now, It.IsAny<CancellationToken>()))
            .ReturnsAsync([]);

        var count = await CreateService().ExpireNoShowModelsAsync(now);

        Assert.Equal(0, count);
    }
}
