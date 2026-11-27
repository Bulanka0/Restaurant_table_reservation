namespace Restaurant.Domain.Enums;

public enum ReservationStatus
{
    //бронь создана и автоматически подтверждена
    Confirmed,

    //отменена клиентом
    Cancelled,

    //истекла — клиент не пришёл в течение 15 минут
    Expired
}
