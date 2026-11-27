using AutoMapper;
using Restaurant.Application.Models.Table;
using Restaurant.Application.Services.Abstractions;
using Restaurant.Domain.Enums;
using Restaurant.Domain.Repositories.Abstractions;

namespace Restaurant.Application.Services;

public class TableApplicationService(
    ITableRepository tableRepository,
    IReservationRepository reservationRepository,
    IMapper mapper) : ITableApplicationService
{
    public async Task<IReadOnlyList<TableModel>> GetModelsAsync(
        CancellationToken cancellationToken = default)
        => (await tableRepository.GetAllAsync(cancellationToken, true))
            .Select(mapper.Map<TableModel>)
            .ToList();

    public async Task<TableModel?> GetModelByIdAsync(
        int id,
        CancellationToken cancellationToken = default)
    {
        var table = await tableRepository.GetByIdAsync(id, cancellationToken);
        return table is null ? null : mapper.Map<TableModel>(table);
    }

    public async Task<IReadOnlyList<TableModel>> GetAvailableModelsAsync(
        DateTime startTime,
        DateTime endTime,
        int guestsCount,
        CancellationToken cancellationToken = default)
    {
        if (guestsCount <= 0 || endTime <= startTime)
            return [];

        var tables = await tableRepository.GetAvailableTablesAsync(cancellationToken);
        var reservations = await reservationRepository.GetByDateAsync(startTime.Date, cancellationToken);

        var busyTableIds = reservations
            .Where(reservation => reservation.Status == ReservationStatus.Confirmed
                                  && reservation.StartTime < endTime
                                  && reservation.EndTime > startTime)
            .Select(reservation => reservation.Table.Id)
            .ToHashSet();

        return tables
            .Where(table => table.Seats >= guestsCount
                            && table.IsBookableFor(startTime, endTime)
                            && !busyTableIds.Contains(table.Id))
            .Select(mapper.Map<TableModel>)
            .ToList();
    }
}
