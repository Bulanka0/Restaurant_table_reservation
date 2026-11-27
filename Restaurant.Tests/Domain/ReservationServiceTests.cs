using Restaurant.Domain.Entities;
using Restaurant.Domain.Enums;
using Restaurant.Domain.Exceptions;
using Restaurant.Domain.Services;
using Restaurant.Tests.TestHelpers;
using Xunit;

namespace Restaurant.Tests.Domain;

public class ReservationServiceTests
{
    private readonly ReservationService _service = new();

    [Fact]
    public void CreateReservation_WithValidData_ReturnsConfirmedReservation()
    {
        var reservation = _service.CreateReservation(
            TestData.CreateClient(),
            TestData.CreateTable(),
            TestData.FutureStart,
            TestData.FutureStart.AddHours(2),
            3);

        Assert.Equal(ReservationStatus.Confirmed, reservation.Status);
        Assert.Equal(3, reservation.GuestsCount);
    }

    [Fact]
    public void CreateReservation_WhenClientIsNull_Throws()
    {
        Assert.Throws<ArgumentNullValueException>(
            () => _service.CreateReservation(
                null!,
                TestData.CreateTable(),
                TestData.FutureStart,
                TestData.FutureStart.AddHours(2),
                2));
    }

    [Fact]
    public void CreateReservation_WhenTableIsNull_Throws()
    {
        Assert.Throws<ArgumentNullValueException>(
            () => _service.CreateReservation(
                TestData.CreateClient(),
                null!,
                TestData.FutureStart,
                TestData.FutureStart.AddHours(2),
                2));
    }

    [Fact]
    public void CreateReservation_WhenTableIsUnavailable_Throws()
    {
        var table = TestData.CreateTable();
        table.MakeUnavailable();

        Assert.Throws<TableNotAvailableException>(
            () => _service.CreateReservation(
                TestData.CreateClient(),
                table,
                TestData.FutureStart,
                TestData.FutureStart.AddHours(2),
                2));
    }

    [Fact]
    public void CreateReservation_WhenGuestsExceedSeats_Throws()
    {
        Assert.Throws<TableSeatsExceededException>(
            () => _service.CreateReservation(
                TestData.CreateClient(),
                TestData.CreateTable(seats: 2),
                TestData.FutureStart,
                TestData.FutureStart.AddHours(2),
                3));
    }

    [Theory]
    [InlineData(9, 11)]
    [InlineData(21, 23)]
    public void CreateReservation_OutsideTableWindow_Throws(int startHour, int endHour)
    {
        var start = TestData.FutureStart.Date.AddHours(startHour);
        var end = TestData.FutureStart.Date.AddHours(endHour);

        Assert.Throws<ReservationOutsideTableBookingHoursException>(
            () => _service.CreateReservation(
                TestData.CreateClient(),
                TestData.CreateTable(),
                start,
                end,
                2));
    }

    [Fact]
    public void TransferReservation_WithValidData_UpdatesReservation()
    {
        var reservation = TestData.CreateReservation();
        var newTable = TestData.CreateTable(id: 2, number: 6, seats: 2);
        var newStart = reservation.StartTime.Date.AddHours(18);

        _service.TransferReservation(reservation, newTable, newStart, newStart.AddHours(1), 2);

        Assert.Equal(newTable, reservation.Table);
        Assert.Equal(newStart, reservation.StartTime);
        Assert.Equal(2, reservation.GuestsCount);
    }

    [Fact]
    public void TransferReservation_WhenReservationIsNull_Throws()
    {
        Assert.Throws<ArgumentNullValueException>(
            () => _service.TransferReservation(
                null!,
                TestData.CreateTable(),
                TestData.FutureStart,
                TestData.FutureStart.AddHours(1),
                2));
    }

    [Fact]
    public void TransferReservation_WhenTableIsNull_Throws()
    {
        Assert.Throws<ArgumentNullValueException>(
            () => _service.TransferReservation(
                TestData.CreateReservation(),
                null!,
                TestData.FutureStart,
                TestData.FutureStart.AddHours(1),
                2));
    }

    [Fact]
    public void TransferReservation_WhenNewTableIsUnavailable_Throws()
    {
        var newTable = TestData.CreateTable(id: 2, number: 6);
        newTable.MakeUnavailable();

        Assert.Throws<TableNotAvailableException>(
            () => _service.TransferReservation(
                TestData.CreateReservation(),
                newTable,
                TestData.FutureStart,
                TestData.FutureStart.AddHours(1),
                2));
    }

    [Fact]
    public void TransferReservation_WhenGuestsExceedSeats_Throws()
    {
        Assert.Throws<TableSeatsExceededException>(
            () => _service.TransferReservation(
                TestData.CreateReservation(),
                TestData.CreateTable(id: 2, number: 6, seats: 2),
                TestData.FutureStart,
                TestData.FutureStart.AddHours(1),
                3));
    }

    [Fact]
    public void TransferReservation_OutsideNewTableWindow_Throws()
    {
        var start = TestData.FutureStart.Date.AddHours(23);

        Assert.Throws<ReservationOutsideTableBookingHoursException>(
            () => _service.TransferReservation(
                TestData.CreateReservation(),
                TestData.CreateTable(id: 2, number: 6),
                start,
                start.AddHours(1),
                2));
    }

    [Fact]
    public void ExpireNoShowReservation_WhenReservationIsNull_Throws()
    {
        Assert.Throws<ArgumentNullValueException>(
            () => _service.ExpireNoShowReservation(null!, DateTime.UtcNow));
    }

    [Fact]
    public void ExpireNoShowReservation_AfterGracePeriod_ExpiresReservation()
    {
        var reservation = TestData.CreateReservation();

        _service.ExpireNoShowReservation(reservation, reservation.StartTime.AddMinutes(15));

        Assert.Equal(ReservationStatus.Expired, reservation.Status);
    }

    [Fact]
    public void ExpireNoShowReservation_BeforeGracePeriod_Throws()
    {
        var reservation = TestData.CreateReservation();

        Assert.Throws<InvalidReservationStatusException>(
            () => _service.ExpireNoShowReservation(reservation, reservation.StartTime.AddMinutes(5)));
    }
}
