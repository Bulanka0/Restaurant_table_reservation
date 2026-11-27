using Restaurant.Domain.Entities;
using Restaurant.Domain.Enums;
using Restaurant.Domain.Exceptions;
using Restaurant.Tests.TestHelpers;
using Xunit;

namespace Restaurant.Tests.Domain;

public class ReservationTests
{
    [Fact]
    public void Constructor_SetsPropertiesAndConfirmsAutomatically()
    {
        var client = TestData.CreateClient();
        var table = TestData.CreateTable();
        var start = TestData.FutureStart;

        var reservation = new Reservation(client, table, start, start.AddHours(2), 3);

        Assert.Equal(client, reservation.Client);
        Assert.Equal(table, reservation.Table);
        Assert.Equal(start, reservation.StartTime);
        Assert.Equal(start.AddHours(2), reservation.EndTime);
        Assert.Equal(3, reservation.GuestsCount);
        Assert.Equal(ReservationStatus.Confirmed, reservation.Status);
    }

    [Fact]
    public void Constructor_WhenClientIsNull_Throws()
    {
        Assert.Throws<ArgumentNullValueException>(
            () => new Reservation(null!, TestData.CreateTable(), TestData.FutureStart, TestData.FutureStart.AddHours(2), 2));
    }

    [Fact]
    public void Constructor_WhenTableIsNull_Throws()
    {
        Assert.Throws<ArgumentNullValueException>(
            () => new Reservation(TestData.CreateClient(), null!, TestData.FutureStart, TestData.FutureStart.AddHours(2), 2));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void Constructor_WithInvalidGuestsCount_Throws(int guestsCount)
    {
        Assert.Throws<InvalidGuestsCountException>(
            () => new Reservation(
                TestData.CreateClient(),
                TestData.CreateTable(),
                TestData.FutureStart,
                TestData.FutureStart.AddHours(2),
                guestsCount));
    }

    [Fact]
    public void Constructor_WithPastStartTime_Throws()
    {
        var past = DateTime.UtcNow.AddMinutes(-1);

        Assert.Throws<InvalidReservationTimeException>(
            () => new Reservation(TestData.CreateClient(), TestData.CreateTable(), past, past.AddHours(2), 2));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void Constructor_WithInvalidEndTime_Throws(int hoursToAdd)
    {
        var start = TestData.FutureStart;

        Assert.Throws<InvalidReservationTimeException>(
            () => new Reservation(
                TestData.CreateClient(),
                TestData.CreateTable(),
                start,
                start.AddHours(hoursToAdd),
                2));
    }

    [Fact]
    public void IsNoShow_UsesFifteenMinuteGracePeriod()
    {
        var reservation = TestData.CreateReservation();
        var start = reservation.StartTime;

        Assert.Equal(TimeSpan.FromMinutes(15), Reservation.NoShowGracePeriod);
        Assert.False(reservation.IsNoShow(start.AddMinutes(14)));
        Assert.True(reservation.IsNoShow(start.AddMinutes(15)));
        Assert.True(reservation.IsNoShow(start.AddMinutes(20)));
    }

    [Fact]
    public void IsNoShow_WhenReservationIsCancelled_ReturnsFalse()
    {
        var reservation = TestData.CreateReservation();
        reservation.Cancel();

        Assert.False(reservation.IsNoShow(reservation.StartTime.AddHours(1)));
    }

    [Fact]
    public void Expire_BeforeGracePeriod_Throws()
    {
        var reservation = TestData.CreateReservation();

        Assert.Throws<InvalidReservationStatusException>(
            () => reservation.Expire(reservation.StartTime.AddMinutes(5)));

        Assert.Equal(ReservationStatus.Confirmed, reservation.Status);
    }

    [Fact]
    public void Expire_AfterGracePeriod_SetsExpiredStatus()
    {
        var reservation = TestData.CreateReservation();

        reservation.Expire(reservation.StartTime.AddMinutes(15));

        Assert.Equal(ReservationStatus.Expired, reservation.Status);
    }

    [Fact]
    public void Expire_WhenAlreadyCancelled_Throws()
    {
        var reservation = TestData.CreateReservation();
        reservation.Cancel();

        Assert.Throws<InvalidReservationStatusException>(
            () => reservation.Expire(reservation.StartTime.AddHours(1)));
    }

    [Fact]
    public void Cancel_ChangesStatusToCancelled()
    {
        var reservation = TestData.CreateReservation();

        reservation.Cancel();

        Assert.Equal(ReservationStatus.Cancelled, reservation.Status);
    }

    [Fact]
    public void Cancel_WhenAlreadyCancelled_Throws()
    {
        var reservation = TestData.CreateReservation();
        reservation.Cancel();

        Assert.Throws<ReservationAlreadyCancelledException>(() => reservation.Cancel());
    }

    [Fact]
    public void Cancel_WhenExpired_Throws()
    {
        var reservation = TestData.CreateReservation();
        reservation.Expire(reservation.StartTime.AddMinutes(15));

        Assert.Throws<InvalidReservationStatusException>(() => reservation.Cancel());
    }

    [Fact]
    public void Transfer_ChangesTableTimeAndGuests()
    {
        var reservation = TestData.CreateReservation();
        var newTable = TestData.CreateTable(id: 2, number: 6, seats: 2);
        var newStart = reservation.StartTime.AddDays(1);

        reservation.Transfer(newTable, newStart, newStart.AddHours(1), 2);

        Assert.Equal(newTable, reservation.Table);
        Assert.Equal(newStart, reservation.StartTime);
        Assert.Equal(newStart.AddHours(1), reservation.EndTime);
        Assert.Equal(2, reservation.GuestsCount);
        Assert.Equal(ReservationStatus.Confirmed, reservation.Status);
    }

    [Fact]
    public void Transfer_WhenNewTableIsNull_Throws()
    {
        var reservation = TestData.CreateReservation();
        var newStart = reservation.StartTime.AddDays(1);

        Assert.Throws<ArgumentNullValueException>(
            () => reservation.Transfer(null!, newStart, newStart.AddHours(1), 2));
    }

    [Fact]
    public void Transfer_WithPastStartTime_Throws()
    {
        var reservation = TestData.CreateReservation();
        var past = DateTime.UtcNow.AddMinutes(-1);

        Assert.Throws<InvalidReservationTimeException>(
            () => reservation.Transfer(TestData.CreateTable(), past, past.AddHours(1), 2));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void Transfer_WithInvalidEndTime_Throws(int hoursToAdd)
    {
        var reservation = TestData.CreateReservation();
        var newStart = reservation.StartTime.AddDays(1);

        Assert.Throws<InvalidReservationTimeException>(
            () => reservation.Transfer(
                TestData.CreateTable(),
                newStart,
                newStart.AddHours(hoursToAdd),
                2));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void Transfer_WithInvalidGuestsCount_Throws(int guestsCount)
    {
        var reservation = TestData.CreateReservation();
        var newStart = reservation.StartTime.AddDays(1);

        Assert.Throws<InvalidGuestsCountException>(
            () => reservation.Transfer(
                TestData.CreateTable(),
                newStart,
                newStart.AddHours(1),
                guestsCount));
    }

    [Fact]
    public void Transfer_WhenCancelled_Throws()
    {
        var reservation = TestData.CreateReservation();
        reservation.Cancel();
        var newStart = reservation.StartTime.AddDays(1);

        Assert.Throws<InvalidReservationStatusException>(
            () => reservation.Transfer(TestData.CreateTable(), newStart, newStart.AddHours(1), 2));
    }

    [Fact]
    public void Transfer_WhenExpired_Throws()
    {
        var reservation = TestData.CreateReservation();
        reservation.Expire(reservation.StartTime.AddMinutes(15));
        var newStart = reservation.StartTime.AddDays(1);

        Assert.Throws<InvalidReservationStatusException>(
            () => reservation.Transfer(TestData.CreateTable(), newStart, newStart.AddHours(1), 2));
    }
}
