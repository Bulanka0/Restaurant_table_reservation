using Restaurant.Domain.Entities;
using Restaurant.Domain.Exceptions;

namespace Restaurant.Domain.Services;

public class ReservationService
{
    //Создать новую бронь.
    //Проверяет доступность столика, его вместимость и собственное окно бронирования.
    //Бронь сразу получает статус Confirmed — администратора в системе нет.
    public Reservation CreateReservation(
        Client client,
        Table table,
        DateTime startTime,
        DateTime endTime,
        int guestsCount)
    {
        if (client is null)
            throw new ArgumentNullValueException(nameof(client));

        if (table is null)
            throw new ArgumentNullValueException(nameof(table));

        EnsureTableCanBeBooked(table, startTime, endTime, guestsCount);

        return new Reservation(client, table, startTime, endTime, guestsCount);
    }

    //Перенести бронь на другое время или другой столик
    public void TransferReservation(
        Reservation reservation,
        Table newTable,
        DateTime newStartTime,
        DateTime newEndTime,
        int newGuestsCount)
    {
        if (reservation is null)
            throw new ArgumentNullValueException(nameof(reservation));

        if (newTable is null)
            throw new ArgumentNullValueException(nameof(newTable));

        EnsureTableCanBeBooked(newTable, newStartTime, newEndTime, newGuestsCount);

        reservation.Transfer(newTable, newStartTime, newEndTime, newGuestsCount);
    }

    //Аннулировать бронь, если клиент не пришёл в течение 15 минут.
    //Вызывается фоновой обработкой по расписанию.
    public void ExpireNoShowReservation(Reservation reservation, DateTime now)
    {
        if (reservation is null)
            throw new ArgumentNullValueException(nameof(reservation));

        reservation.Expire(now);
    }

    //Общие проверки для создания и переноса брони
    private static void EnsureTableCanBeBooked(
        Table table,
        DateTime startTime,
        DateTime endTime,
        int guestsCount)
    {
        //столик недоступен
        if (!table.IsAvailable)
            throw new TableNotAvailableException(table.Number);

        //гостей больше чем мест
        if (guestsCount > table.Seats)
            throw new TableSeatsExceededException(guestsCount, table.Seats);

        //время брони вне окна бронирования столика
        if (!table.IsBookableFor(startTime, endTime))
            throw new ReservationOutsideTableBookingHoursException(
                table.Number,
                table.BookableFrom,
                table.BookableTo,
                startTime,
                endTime);
    }
}
