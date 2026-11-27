using Restaurant.Domain.Entities;
using Restaurant.ValueObjects;

namespace Restaurant.Tests.TestHelpers;

internal static class TestData
{
    public const string ClientName = "Юлия Иванова";
    public const string ClientPhone = "+79001234567";

    public static DateTime FutureStart => DateTime.UtcNow.Date.AddDays(1).AddHours(13);

    public static Client CreateClient(string name = ClientName, string phone = ClientPhone)
        => new(new PersonName(name), new Phone(phone));

    public static Table CreateTable(
        int id = 1,
        int number = 5,
        int seats = 4,
        TimeSpan? bookableFrom = null,
        TimeSpan? bookableTo = null)
        => new(
            id,
            number,
            seats,
            bookableFrom ?? TimeSpan.FromHours(10),
            bookableTo ?? TimeSpan.FromHours(22));

    public static Reservation CreateReservation(
        Client? client = null,
        Table? table = null,
        DateTime? start = null,
        int guestsCount = 3)
    {
        var startTime = start ?? FutureStart;
        return new Reservation(
            client ?? CreateClient(),
            table ?? CreateTable(),
            startTime,
            startTime.AddHours(2),
            guestsCount);
    }
}
