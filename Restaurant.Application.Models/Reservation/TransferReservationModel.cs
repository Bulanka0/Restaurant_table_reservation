using Restaurant.Application.Models.Base;

namespace Restaurant.Application.Models.Reservation;

public record class TransferReservationModel(
    Guid ReservationId,
    int NewTableId,
    DateTime NewStartTime,
    DateTime NewEndTime,
    int NewGuestsCount) : ICreateModel;
