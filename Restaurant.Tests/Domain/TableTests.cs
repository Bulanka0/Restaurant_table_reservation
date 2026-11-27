using Restaurant.Domain.Entities;
using Restaurant.Domain.Exceptions;
using Restaurant.Tests.TestHelpers;
using Xunit;

namespace Restaurant.Tests.Domain;

public class TableTests
{
    [Fact]
    public void Constructor_SetsProperties()
    {
        var table = new Table(1, 5, 4, TimeSpan.FromHours(10), TimeSpan.FromHours(22));

        Assert.Equal(1, table.Id);
        Assert.Equal(5, table.Number);
        Assert.Equal(4, table.Seats);
        Assert.True(table.IsAvailable);
        Assert.Equal(TimeSpan.FromHours(10), table.BookableFrom);
        Assert.Equal(TimeSpan.FromHours(22), table.BookableTo);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void Constructor_WithInvalidNumber_Throws(int number)
    {
        Assert.Throws<ArgumentNullValueException>(
            () => new Table(1, number, 4, TimeSpan.FromHours(10), TimeSpan.FromHours(22)));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void Constructor_WithInvalidSeats_Throws(int seats)
    {
        Assert.Throws<ArgumentNullValueException>(
            () => new Table(1, 5, seats, TimeSpan.FromHours(10), TimeSpan.FromHours(22)));
    }

    [Theory]
    [InlineData(-1, 10)]
    [InlineData(24, 25)]
    [InlineData(10, 0)]
    [InlineData(10, 25)]
    [InlineData(10, 10)]
    [InlineData(12, 10)]
    public void Constructor_WithInvalidBookingHours_Throws(int fromHours, int toHours)
    {
        Assert.Throws<InvalidBookingHoursException>(
            () => new Table(
                1,
                5,
                4,
                TimeSpan.FromHours(fromHours),
                TimeSpan.FromHours(toHours)));
    }

    [Fact]
    public void Constructor_WithFullDayBookingWindow_IsValid()
    {
        var table = new Table(1, 5, 4, TimeSpan.Zero, TimeSpan.FromHours(24));

        Assert.Equal(TimeSpan.Zero, table.BookableFrom);
        Assert.Equal(TimeSpan.FromHours(24), table.BookableTo);
    }

    [Fact]
    public void UpdateBookingHours_ChangesWindow()
    {
        var table = TestData.CreateTable();

        table.UpdateBookingHours(TimeSpan.FromHours(9), TimeSpan.FromHours(21));

        Assert.Equal(TimeSpan.FromHours(9), table.BookableFrom);
        Assert.Equal(TimeSpan.FromHours(21), table.BookableTo);
    }

    [Fact]
    public void UpdateBookingHours_WithInvalidWindow_ThrowsAndKeepsOldValue()
    {
        var table = TestData.CreateTable();

        Assert.Throws<InvalidBookingHoursException>(
            () => table.UpdateBookingHours(TimeSpan.FromHours(22), TimeSpan.FromHours(10)));

        Assert.Equal(TimeSpan.FromHours(10), table.BookableFrom);
        Assert.Equal(TimeSpan.FromHours(22), table.BookableTo);
    }

    [Theory]
    [InlineData(13, 15, true)]
    [InlineData(10, 22, true)]
    [InlineData(9, 12, false)]
    [InlineData(12, 23, false)]
    [InlineData(15, 15, false)]
    [InlineData(16, 14, false)]
    public void IsBookableFor_ChecksWindow(int startHour, int endHour, bool expected)
    {
        var table = TestData.CreateTable();
        var start = TestData.FutureStart.Date.AddHours(startHour);
        var end = TestData.FutureStart.Date.AddHours(endHour);

        Assert.Equal(expected, table.IsBookableFor(start, end));
    }

    [Fact]
    public void IsBookableFor_WhenReservationCrossesMidnight_ReturnsFalse()
    {
        var table = TestData.CreateTable();
        var start = TestData.FutureStart.Date.AddHours(21);
        var end = start.AddDays(1).AddHours(1);

        Assert.False(table.IsBookableFor(start, end));
    }

    [Fact]
    public void MakeUnavailableAndAvailable_ChangesState()
    {
        var table = TestData.CreateTable();

        table.MakeUnavailable();
        Assert.False(table.IsAvailable);

        table.MakeAvailable();
        Assert.True(table.IsAvailable);
    }
}
