using Restaurant.Application.Models.Base;

namespace Restaurant.Application.Models.Reservation;

public record class CreateReservationModel(
    Guid ClientId,
    int TableId,
    DateTime StartTime,
    DateTime EndTime,
    int GuestsCount) : ICreateModel;
