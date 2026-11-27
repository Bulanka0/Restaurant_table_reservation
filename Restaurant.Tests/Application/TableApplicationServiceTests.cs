using AutoMapper;
using Moq;
using Restaurant.Application.Services;
using Restaurant.Domain.Entities;
using Restaurant.Domain.Repositories.Abstractions;
using Restaurant.Tests.TestHelpers;
using Xunit;

namespace Restaurant.Tests.Application;

public class TableApplicationServiceTests
{
    private readonly Mock<ITableRepository> _tableRepository = new();
    private readonly Mock<IReservationRepository> _reservationRepository = new();
    private readonly IMapper _mapper = MapperFactory.Create();

    private TableApplicationService CreateService()
        => new(_tableRepository.Object, _reservationRepository.Object, _mapper);

    [Fact]
    public async Task GetModelsAsync_ReturnsMappedTables()
    {
        var first = TestData.CreateTable();
        var second = TestData.CreateTable(id: 2, number: 6, seats: 2);
        _tableRepository
            .Setup(repository => repository.GetAllAsync(It.IsAny<CancellationToken>(), true))
            .ReturnsAsync([first, second]);

        var models = await CreateService().GetModelsAsync();

        Assert.Equal(2, models.Count);
        Assert.Equal(first.Number, models[0].Number);
        Assert.Equal(second.Seats, models[1].Seats);
    }

    [Fact]
    public async Task GetModelByIdAsync_WhenFound_ReturnsModel()
    {
        var table = TestData.CreateTable();
        _tableRepository
            .Setup(repository => repository.GetByIdAsync(table.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(table);

        var model = await CreateService().GetModelByIdAsync(table.Id);

        Assert.NotNull(model);
        Assert.Equal(table.Id, model.Id);
    }

    [Fact]
    public async Task GetModelByIdAsync_WhenNotFound_ReturnsNull()
    {
        _tableRepository
            .Setup(repository => repository.GetByIdAsync(It.IsAny<int>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((Table?)null);

        var model = await CreateService().GetModelByIdAsync(99);

        Assert.Null(model);
    }

    [Fact]
    public async Task GetAvailableModelsAsync_FiltersBySeatsWindowAndBusyReservations()
    {
        var start = TestData.FutureStart.Date.AddHours(13);
        var end = start.AddHours(2);

        var table1 = TestData.CreateTable(id: 1, number: 1, seats: 4);
        var table2 = TestData.CreateTable(id: 2, number: 2, seats: 2);
        var table3 = TestData.CreateTable(
            id: 3,
            number: 3,
            seats: 4,
            bookableFrom: TimeSpan.FromHours(12),
            bookableTo: TimeSpan.FromHours(20));

        var busyReservation = TestData.CreateReservation(table: table1, start: start);
        var cancelledReservation = TestData.CreateReservation(table: table3, start: start);
        cancelledReservation.Cancel();
        var nonOverlappingReservation = TestData.CreateReservation(table: table2, start: start.Date.AddHours(18));

        _tableRepository
            .Setup(repository => repository.GetAvailableTablesAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync([table1, table2, table3]);
        _reservationRepository
            .Setup(repository => repository.GetByDateAsync(start.Date, It.IsAny<CancellationToken>()))
            .ReturnsAsync([busyReservation, cancelledReservation, nonOverlappingReservation]);

        var models = await CreateService().GetAvailableModelsAsync(start, end, guestsCount: 3);

        var model = Assert.Single(models);
        Assert.Equal(table3.Id, model.Id);
        _reservationRepository.Verify(
            repository => repository.GetByDateAsync(start.Date, It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Fact]
    public async Task GetAvailableModelsAsync_KeepsNonOverlappingReservations()
    {
        var start = TestData.FutureStart.Date.AddHours(13);
        var end = start.AddHours(2);
        var table1 = TestData.CreateTable(id: 1, number: 1);
        var table2 = TestData.CreateTable(id: 2, number: 2, seats: 2);

        _tableRepository
            .Setup(repository => repository.GetAvailableTablesAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync([table1, table2]);
        _reservationRepository
            .Setup(repository => repository.GetByDateAsync(start.Date, It.IsAny<CancellationToken>()))
            .ReturnsAsync([TestData.CreateReservation(table: table2, start: start.Date.AddHours(18))]);

        var models = await CreateService().GetAvailableModelsAsync(start, end, guestsCount: 2);

        Assert.Equal(2, models.Count);
    }

    [Fact]
    public async Task GetAvailableModelsAsync_FiltersByTableWindow()
    {
        var start = TestData.FutureStart.Date.AddHours(13);
        var end = start.AddHours(2);
        var table = TestData.CreateTable(
            bookableFrom: TimeSpan.FromHours(10),
            bookableTo: TimeSpan.FromHours(12));

        _tableRepository
            .Setup(repository => repository.GetAvailableTablesAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync([table]);
        _reservationRepository
            .Setup(repository => repository.GetByDateAsync(start.Date, It.IsAny<CancellationToken>()))
            .ReturnsAsync([]);

        var models = await CreateService().GetAvailableModelsAsync(start, end, guestsCount: 2);

        Assert.Empty(models);
    }

    [Fact]
    public async Task GetAvailableModelsAsync_WhenNoTables_ReturnsEmpty()
    {
        var start = TestData.FutureStart.Date.AddHours(13);
        _tableRepository
            .Setup(repository => repository.GetAvailableTablesAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync([]);
        _reservationRepository
            .Setup(repository => repository.GetByDateAsync(start.Date, It.IsAny<CancellationToken>()))
            .ReturnsAsync([]);

        var models = await CreateService().GetAvailableModelsAsync(
            start,
            start.AddHours(1),
            guestsCount: 2);

        Assert.Empty(models);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public async Task GetAvailableModelsAsync_WithInvalidGuestsCount_ReturnsEmpty(int guestsCount)
    {
        var models = await CreateService().GetAvailableModelsAsync(
            TestData.FutureStart,
            TestData.FutureStart.AddHours(1),
            guestsCount);

        Assert.Empty(models);
        _tableRepository.Verify(
            repository => repository.GetAvailableTablesAsync(It.IsAny<CancellationToken>()),
            Times.Never);
    }

    [Fact]
    public async Task GetAvailableModelsAsync_WithInvalidInterval_ReturnsEmpty()
    {
        var start = TestData.FutureStart;

        var models = await CreateService().GetAvailableModelsAsync(
            start,
            start.AddHours(-1),
            guestsCount: 2);

        Assert.Empty(models);
        _tableRepository.Verify(
            repository => repository.GetAvailableTablesAsync(It.IsAny<CancellationToken>()),
            Times.Never);
    }
}
