using Restaurant.Application.Models.Reservation;

namespace Restaurant.Application.Services.Abstractions;

public interface IReservationApplicationService
{
    Task<ReservationModel?> GetModelByIdAsync(Guid id, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<ReservationModel>> GetModelsAsync(CancellationToken cancellationToken = default);

    Task<IReadOnlyList<ReservationModel>> GetModelsByClientIdAsync(
        Guid clientId,
        CancellationToken cancellationToken = default);

    Task<ReservationModel?> CreateModelAsync(
        CreateReservationModel model,
        CancellationToken cancellationToken = default);

    Task<bool> CancelModelAsync(Guid id, CancellationToken cancellationToken = default);

    Task<bool> TransferModelAsync(
        TransferReservationModel model,
        CancellationToken cancellationToken = default);

    //аннулирует брони, по которым клиент не пришёл в течение 15 минут
    Task<int> ExpireNoShowModelsAsync(DateTime now, CancellationToken cancellationToken = default);
}
