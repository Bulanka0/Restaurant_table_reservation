using Restaurant.Application.Models.Table;

namespace Restaurant.Application.Services.Abstractions;

public interface ITableApplicationService
{
    Task<TableModel?> GetModelByIdAsync(int id, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<TableModel>> GetModelsAsync(CancellationToken cancellationToken = default);

    //столики, доступные для брони на указанный интервал с учётом мест и занятости
    Task<IReadOnlyList<TableModel>> GetAvailableModelsAsync(
        DateTime startTime,
        DateTime endTime,
        int guestsCount,
        CancellationToken cancellationToken = default);
}
