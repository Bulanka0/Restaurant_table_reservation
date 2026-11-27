namespace Restaurant.Domain.Exceptions;

public class InvalidBookingHoursException(TimeSpan bookableFrom, TimeSpan bookableTo)
    : DomainException($"Некорректное окно бронирования столика: начало ({bookableFrom:hh\\:mm}) должно быть раньше окончания ({bookableTo:hh\\:mm}), а обе границы — в пределах суток.");
