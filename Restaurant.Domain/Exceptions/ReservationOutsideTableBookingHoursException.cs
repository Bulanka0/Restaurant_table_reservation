namespace Restaurant.Domain.Exceptions;

public class ReservationOutsideTableBookingHoursException(
    int tableNumber,
    TimeSpan bookableFrom,
    TimeSpan bookableTo,
    DateTime startTime,
    DateTime endTime)
    : DomainException($"Столик №{tableNumber} можно бронировать только с {bookableFrom:hh\\:mm} до {bookableTo:hh\\:mm}, а выбрано {startTime:HH:mm}–{endTime:HH:mm}.");
