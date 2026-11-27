# Система бронирования столиков ресторана
**Курсовая работа по дисциплине:** Технологии программирования

**Выполнила:** студент группы 210 Кадетова А.С.

---

## О проекте

Бэкенд-приложение для бронирования столиков в ресторане.

В системе один пользователь — **клиент**. Администратора нет: бронь подтверждается автоматически в момент создания. Каждый столик хранит собственное окно бронирования (`bookable_from`–`bookable_to`), поэтому разные столики могут быть доступны в разное время.

**Клиент** может:
- Просматривать доступные столики
- Создать бронь (сразу получает статус `Confirmed`)
- Отменить бронь
- Перенести бронь на другое время или другой столик

**Система** автоматически:
- Подтверждает созданную бронь
- Аннулирует бронь (`Expired`), если клиент не пришёл в течение 15 минут после начала

---

## Диаграмма вариантов использования (Use Case)

![Use Case диаграмма](docs/usecase.png)

---

## ER-диаграмма базы данных

![ER диаграмма](docs/er.png)

### Таблицы

| Таблица | Описание |
|---|---|
| `clients` | Клиенты (id, name, phone) |
| `tables` | Столики (id, number, seats, is_available, bookable_from, bookable_to) |
| `reservations` | Брони (id, client_id, table_id, start_time, end_time, guests_count, status) |

### Связи

- `clients` 1 — N `reservations` — один клиент может иметь несколько броней
- `tables` 1 — N `reservations` — у одного столика может быть несколько броней

### Статусы брони

| Статус | Описание |
|---|---|
| `Confirmed` | Бронь создана и автоматически подтверждена |
| `Cancelled` | Бронь отменена клиентом |
| `Expired` | Клиент не пришёл в течение 15 минут после начала брони |

---

## Слои приложения

| Слой | Проекты | Назначение |
|---|---|---|
| Domain | `Restaurant.Domain`, `Restaurant.ValueObjects`, `Restaurant.Domain.Services`, `Restaurant.Domain.Repositories.Abstractions` | Сущности, value objects, бизнес-правила и интерфейсы репозиториев |
| Application | `Restaurant.Application.Models`, `Restaurant.Application.Services` | Сценарии использования, DTO и маппинг доменных сущностей в модели |
| Infrastructure | `Restaurant.Infrastructure.EntityFramework` | EF Core, конфигурации, миграции и реализации репозиториев |

Application-слой не зависит от EF Core и Infrastructure: он работает через интерфейсы репозиториев и доменные сервисы. Маппинг сущностей в модели выполняется через AutoMapper (`ApplicationProfile`).

### Application-сервисы

| Сервис | Сценарии |
|---|---|
| `ClientApplicationService` | создание, получение, поиск по телефону, изменение и удаление клиента |
| `TableApplicationService` | получение столиков и подбор доступных столиков на интервал с учётом мест и занятости |
| `ReservationApplicationService` | создание, отмена, перенос брони и автоматическое аннулирование неявок через 15 минут |

---

## Тесты

Тесты написаны на **xUnit**, репозитории в Application-тестах замоканы через **Moq**, инфраструктура проверяется на **EF Core InMemory**.

```bash
dotnet test Restaurant.Tests/Restaurant.Tests.csproj
```

Покрытие собирается так:

```bash
dotnet test Restaurant.Tests/Restaurant.Tests.csproj \
  --collect:"XPlat Code Coverage" \
  --settings Restaurant.Tests/coverlet.runsettings
```

Текущий результат: **187 тестов**, **100% покрытия** по строкам, ветвям и методам. Из покрытия исключены только консольный `Program.cs` и сгенерированные миграции.

---

## Технологии

- .NET 10
- Entity Framework Core 9
- PostgreSQL
- Clean Architecture (Domain, ValueObjects, Domain.Services, Repositories.Abstractions, Infrastructure.EntityFramework)
