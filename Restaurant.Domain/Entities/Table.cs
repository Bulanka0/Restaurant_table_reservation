using Restaurant.Domain.Entities.Base;
using Restaurant.Domain.Exceptions;

namespace Restaurant.Domain.Entities;

//столик ресторана
//каждый столик хранит собственное окно бронирования:
//с какого и по какое время его можно забронировать
public class Table : Entity<int>
{
    public int Number { get; private set; }
    public int Seats { get; private set; }
    public bool IsAvailable { get; private set; }

    //время, с которого столик можно бронировать
    public TimeSpan BookableFrom { get; private set; }

    //время, до которого столик можно бронировать
    public TimeSpan BookableTo { get; private set; }

    protected Table()
    {
    }

    public Table(int id, int number, int seats, TimeSpan bookableFrom, TimeSpan bookableTo)
        : base(id)
    {
        if (number <= 0)
            throw new ArgumentNullValueException(nameof(number));

        if (seats <= 0)
            throw new ArgumentNullValueException(nameof(seats));

        ValidateBookingHours(bookableFrom, bookableTo);

        Number = number;
        Seats = seats;
        BookableFrom = bookableFrom;
        BookableTo = bookableTo;
        IsAvailable = true;
    }

    //изменить окно бронирования столика
    public void UpdateBookingHours(TimeSpan bookableFrom, TimeSpan bookableTo)
    {
        ValidateBookingHours(bookableFrom, bookableTo);

        BookableFrom = bookableFrom;
        BookableTo = bookableTo;
    }

    //можно ли забронировать столик на указанный промежуток времени
    public bool IsBookableFor(DateTime startTime, DateTime endTime)
        => startTime.Date == endTime.Date
           && endTime > startTime
           && startTime.TimeOfDay >= BookableFrom
           && endTime.TimeOfDay <= BookableTo;

    public void MakeAvailable()
    {
        IsAvailable = true;
    }

    public void MakeUnavailable()
    {
        IsAvailable = false;
    }

    private static void ValidateBookingHours(TimeSpan bookableFrom, TimeSpan bookableTo)
    {
        if (bookableFrom < TimeSpan.Zero || bookableFrom >= TimeSpan.FromDays(1))
            throw new InvalidBookingHoursException(bookableFrom, bookableTo);

        if (bookableTo <= TimeSpan.Zero || bookableTo > TimeSpan.FromDays(1))
            throw new InvalidBookingHoursException(bookableFrom, bookableTo);

        if (bookableFrom >= bookableTo)
            throw new InvalidBookingHoursException(bookableFrom, bookableTo);
    }
}
