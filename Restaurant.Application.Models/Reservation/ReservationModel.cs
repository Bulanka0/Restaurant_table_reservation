using Restaurant.Application.Models.Base;

namespace Restaurant.Application.Models.Reservation;

public record class ReservationModel(
    Guid Id,
    Guid ClientId,
    int TableId,
    DateTime StartTime,
    DateTime EndTime,
    int GuestsCount,
    string Status) : IModel<Guid>;
