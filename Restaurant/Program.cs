using Restaurant.Domain.Entities;
using Restaurant.Domain.Exceptions;
using Restaurant.Domain.Services;
using Restaurant.ValueObjects;

Console.WriteLine("проверка доменного слоя ресторана\n");

var service = new ReservationService();

//клиент
var client = new Client(
    new PersonName("Юлия Иванова"),
    new Phone("+79001234567"));

Console.WriteLine($"Клиент: {client.Name} | {client.Phone} | Id: {client.Id}\n");

//столик №5: 4 места, бронируется с 10:00 до 22:00
var table = new Table(
    id: 1,
    number: 5,
    seats: 4,
    bookableFrom: new TimeSpan(10, 0, 0),
    bookableTo: new TimeSpan(22, 0, 0));

Console.WriteLine($"Столик №{table.Number}, мест: {table.Seats}, доступен: {table.IsAvailable}");
Console.WriteLine($"Окно бронирования: {table.BookableFrom:hh\\:mm}–{table.BookableTo:hh\\:mm}\n");

//второй столик: 2 места, бронируется с 12:00 до 20:00
var smallTable = new Table(
    id: 2,
    number: 6,
    seats: 2,
    bookableFrom: new TimeSpan(12, 0, 0),
    bookableTo: new TimeSpan(20, 0, 0));

//создание брони (завтра в 13:00–15:00)
var start = DateTime.UtcNow.Date.AddDays(1).AddHours(13);
var end = start.AddHours(2);

var reservation = service.CreateReservation(client, table, start, end, guestsCount: 3);
Console.WriteLine($"Бронь создана: {reservation.Id}");
Console.WriteLine($"  Статус:  {reservation.Status} (подтверждена автоматически)");
Console.WriteLine($"  Время:   {reservation.StartTime:HH:mm} – {reservation.EndTime:HH:mm}");
Console.WriteLine($"  Гостей:  {reservation.GuestsCount}\n");

//попытка забронировать столик вне его окна бронирования
Console.Write("Бронь на 23:00: ");
try
{
    var lateStart = start.Date.AddHours(23);
    service.CreateReservation(client, table, lateStart, lateStart.AddHours(1), guestsCount: 2);
}
catch (ReservationOutsideTableBookingHoursException ex)
{
    Console.WriteLine($"Ошибка — {ex.Message}");
}

//перенос брони на другой столик и другое время
var newStart = start.AddDays(1).Date.AddHours(18);
var newEnd = newStart.AddHours(2);

service.TransferReservation(reservation, smallTable, newStart, newEnd, newGuestsCount: 2);
Console.WriteLine($"\nБронь перенесена на столик №{reservation.Table.Number}: {reservation.StartTime:dd.MM HH:mm} – {reservation.EndTime:HH:mm}, гостей: {reservation.GuestsCount}, статус: {reservation.Status}");

//отмена брони
reservation.Cancel();
Console.WriteLine($"\nБронь отменена. Статус: {reservation.Status}");

//повторная отмена
Console.Write("Повторная отмена: ");
try
{
    reservation.Cancel();
}
catch (ReservationAlreadyCancelledException ex)
{
    Console.WriteLine($"Ошибка — {ex.Message}");
}

//правило 15 минут: клиент не пришёл
Console.WriteLine();
var noShowStart = DateTime.UtcNow.Date.AddDays(1).AddHours(13);
var noShow = service.CreateReservation(client, table, noShowStart, noShowStart.AddHours(2), guestsCount: 2);
Console.WriteLine($"Новая бронь на {noShowStart:HH:mm} создана, статус: {noShow.Status}");

var tooEarly = noShowStart.AddMinutes(5);
Console.Write("Попытка аннулировать через 5 минут: ");
try
{
    service.ExpireNoShowReservation(noShow, tooEarly);
}
catch (InvalidReservationStatusException ex)
{
    Console.WriteLine($"Ошибка — {ex.Message}");
}

var checkTime = noShowStart.AddMinutes(20);
service.ExpireNoShowReservation(noShow, checkTime);
Console.WriteLine($"Клиент не пришёл. Через 20 минут бронь аннулирована. Статус: {noShow.Status}");

Console.WriteLine("\nготово");
