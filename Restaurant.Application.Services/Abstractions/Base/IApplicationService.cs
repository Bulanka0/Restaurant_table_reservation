using Restaurant.Application.Models.Base;

namespace Restaurant.Application.Services.Abstractions.Base;

public interface IApplicationService<TModel, TCreateModel, in TId>
    where TModel : IModel<TId>
    where TCreateModel : ICreateModel
    where TId : struct, IEquatable<TId>
{
    Task<TModel?> GetModelByIdAsync(TId id, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<TModel>> GetModelsAsync(CancellationToken cancellationToken = default);

    Task<TModel?> CreateModelAsync(TCreateModel model, CancellationToken cancellationToken = default);

    Task<bool> UpdateModelAsync(TModel model, CancellationToken cancellationToken = default);

    Task<bool> DeleteModelAsync(TId id, CancellationToken cancellationToken = default);
}
