using Restaurant.Application.Models.Client;
using Restaurant.Application.Models.Reservation;
using Restaurant.Application.Models.Table;
using Xunit;

namespace Restaurant.Tests.Application;

public class ApplicationModelTests
{
    [Fact]
    public void TableModel_SupportsDeconstructionEqualityAndWith()
    {
        var model = new TableModel(
            1,
            5,
            4,
            true,
            TimeSpan.FromHours(10),
            TimeSpan.FromHours(22));

        var (id, number, seats, isAvailable, from, to) = model;
        var copy = model with { Seats = 6 };
        var same = new TableModel(
            1,
            5,
            4,
            true,
            TimeSpan.FromHours(10),
            TimeSpan.FromHours(22));

        Assert.Equal(1, id);
        Assert.Equal(5, number);
        Assert.Equal(4, seats);
        Assert.True(isAvailable);
        Assert.Equal(TimeSpan.FromHours(10), from);
        Assert.Equal(TimeSpan.FromHours(22), to);
        Assert.Equal(6, copy.Seats);
        Assert.Equal(model, same);
        Assert.True(model == same);
        Assert.Equal(model.GetHashCode(), same.GetHashCode());
        Assert.Contains(nameof(TableModel), model.ToString());
    }

    [Fact]
    public void ReservationModel_SupportsDeconstructionEqualityAndWith()
    {
        var start = new DateTime(2026, 12, 1, 13, 0, 0, DateTimeKind.Utc);
        var model = new ReservationModel(
            Guid.NewGuid(),
            Guid.NewGuid(),
            1,
            start,
            start.AddHours(2),
            3,
            "Confirmed");

        var (id, clientId, tableId, startTime, endTime, guestsCount, status) = model;
        var copy = model with { GuestsCount = 2 };
        var same = new ReservationModel(
            model.Id,
            model.ClientId,
            model.TableId,
            model.StartTime,
            model.EndTime,
            model.GuestsCount,
            model.Status);

        Assert.Equal(model.Id, id);
        Assert.Equal(model.ClientId, clientId);
        Assert.Equal(model.TableId, tableId);
        Assert.Equal(start, startTime);
        Assert.Equal(start.AddHours(2), endTime);
        Assert.Equal(3, guestsCount);
        Assert.Equal("Confirmed", status);
        Assert.Equal(2, copy.GuestsCount);
        Assert.Equal(model, same);
        Assert.True(model == same);
        Assert.Equal(model.GetHashCode(), same.GetHashCode());
        Assert.Contains(nameof(ReservationModel), model.ToString());
    }

    [Fact]
    public void ClientModel_SupportsEqualityAndWith()
    {
        var id = Guid.NewGuid();
        var model = new ClientModel(id, "Юлия Иванова", "+79001234567");
        var copy = model with { Name = "Анна Петрова" };

        Assert.Equal("Анна Петрова", copy.Name);
        Assert.Equal(model, new ClientModel(id, "Юлия Иванова", "+79001234567"));
        Assert.True(model == new ClientModel(id, "Юлия Иванова", "+79001234567"));
        Assert.Contains(nameof(ClientModel), model.ToString());
    }
}
