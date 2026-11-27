using Restaurant.Application.Models.Client;
using Restaurant.Application.Services.Abstractions.Base;

namespace Restaurant.Application.Services.Abstractions;

public interface IClientApplicationService
    : IApplicationService<ClientModel, CreateClientModel, Guid>
{
    Task<ClientModel?> GetModelByPhoneAsync(string phone, CancellationToken cancellationToken = default);
}
