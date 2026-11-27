using AutoMapper;
using Restaurant.Application.Models.Reservation;
using Restaurant.Application.Services.Abstractions;
using Restaurant.Domain.Enums;
using Restaurant.Domain.Repositories.Abstractions;
using Restaurant.Domain.Services;

namespace Restaurant.Application.Services;

public class ReservationApplicationService(
    IReservationRepository reservationRepository,
    IClientRepository clientRepository,
    ITableRepository tableRepository,
    ReservationService reservationService,
    IMapper mapper) : IReservationApplicationService
{
    public async Task<IReadOnlyList<ReservationModel>> GetModelsAsync(
        CancellationToken cancellationToken = default)
        => (await reservationRepository.GetAllAsync(cancellationToken, true))
            .Select(mapper.Map<ReservationModel>)
            .ToList();

    public async Task<ReservationModel?> GetModelByIdAsync(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        var reservation = await reservationRepository.GetByIdAsync(id, cancellationToken);
        return reservation is null ? null : mapper.Map<ReservationModel>(reservation);
    }

    public async Task<IReadOnlyList<ReservationModel>> GetModelsByClientIdAsync(
        Guid clientId,
        CancellationToken cancellationToken = default)
        => (await reservationRepository.GetByClientIdAsync(clientId, cancellationToken))
            .Select(mapper.Map<ReservationModel>)
            .ToList();

    public async Task<ReservationModel?> CreateModelAsync(
        CreateReservationModel model,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(model);

        var client = await clientRepository.GetByIdAsync(model.ClientId, cancellationToken);
        if (client is null)
            return null;

        var table = await tableRepository.GetByIdAsync(model.TableId, cancellationToken);
        if (table is null)
            return null;

        if (await IsTableBookedAsync(
                table.Id,
                model.StartTime,
                model.EndTime,
                cancellationToken))
            return null;

        var reservation = reservationService.CreateReservation(
            client,
            table,
            model.StartTime,
            model.EndTime,
            model.GuestsCount);

        var createdReservation = await reservationRepository.AddAsync(reservation, cancellationToken);
        return createdReservation is null ? null : mapper.Map<ReservationModel>(createdReservation);
    }

    public async Task<bool> CancelModelAsync(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        var reservation = await reservationRepository.GetByIdAsync(id, cancellationToken);
        if (reservation is null)
            return false;

        reservation.Cancel();
        return await reservationRepository.UpdateAsync(reservation, cancellationToken);
    }

    public async Task<bool> TransferModelAsync(
        TransferReservationModel model,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(model);

        var reservation = await reservationRepository.GetByIdAsync(
            model.ReservationId,
            cancellationToken);
        if (reservation is null)
            return false;

        var newTable = await tableRepository.GetByIdAsync(model.NewTableId, cancellationToken);
        if (newTable is null)
            return false;

        if (await IsTableBookedAsync(
                newTable.Id,
                model.NewStartTime,
                model.NewEndTime,
                cancellationToken,
                model.ReservationId))
            return false;

        reservationService.TransferReservation(
            reservation,
            newTable,
            model.NewStartTime,
            model.NewEndTime,
            model.NewGuestsCount);

        return await reservationRepository.UpdateAsync(reservation, cancellationToken);
    }

    public async Task<int> ExpireNoShowModelsAsync(
        DateTime now,
        CancellationToken cancellationToken = default)
    {
        var candidates = await reservationRepository.GetNoShowCandidatesAsync(now, cancellationToken);
        var expiredCount = 0;

        foreach (var reservation in candidates)
        {
            reservation.Expire(now);

            if (await reservationRepository.UpdateAsync(reservation, cancellationToken))
                expiredCount++;
        }

        return expiredCount;
    }

    private async Task<bool> IsTableBookedAsync(
        int tableId,
        DateTime startTime,
        DateTime endTime,
        CancellationToken cancellationToken,
        Guid? excludedReservationId = null)
    {
        var reservations = await reservationRepository.GetByDateAsync(
            startTime.Date,
            cancellationToken);

        return reservations.Any(reservation =>
            reservation.Table.Id == tableId
            && reservation.Status == ReservationStatus.Confirmed
            && (!excludedReservationId.HasValue || reservation.Id != excludedReservationId.Value)
            && reservation.StartTime < endTime
            && reservation.EndTime > startTime);
    }
}
