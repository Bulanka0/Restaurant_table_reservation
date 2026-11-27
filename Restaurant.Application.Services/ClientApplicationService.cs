using AutoMapper;
using Restaurant.Application.Models.Client;
using Restaurant.Application.Services.Abstractions;
using Restaurant.Domain.Entities;
using Restaurant.Domain.Repositories.Abstractions;
using Restaurant.ValueObjects;

namespace Restaurant.Application.Services;

public class ClientApplicationService(
    IClientRepository clientRepository,
    IMapper mapper) : IClientApplicationService
{
    public async Task<IReadOnlyList<ClientModel>> GetModelsAsync(
        CancellationToken cancellationToken = default)
        => (await clientRepository.GetAllAsync(cancellationToken, true))
            .Select(mapper.Map<ClientModel>)
            .ToList();

    public async Task<ClientModel?> GetModelByIdAsync(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        var client = await clientRepository.GetByIdAsync(id, cancellationToken);
        return client is null ? null : mapper.Map<ClientModel>(client);
    }

    public async Task<ClientModel?> GetModelByPhoneAsync(
        string phone,
        CancellationToken cancellationToken = default)
    {
        var client = await clientRepository.GetByPhoneAsync(phone, cancellationToken);
        return client is null ? null : mapper.Map<ClientModel>(client);
    }

    public async Task<ClientModel?> CreateModelAsync(
        CreateClientModel model,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(model);

        if (await clientRepository.GetByPhoneAsync(model.Phone, cancellationToken) is not null)
            return null;

        var client = new Client(
            new PersonName(model.Name),
            new Phone(model.Phone));

        var createdClient = await clientRepository.AddAsync(client, cancellationToken);
        return createdClient is null ? null : mapper.Map<ClientModel>(createdClient);
    }

    public async Task<bool> UpdateModelAsync(
        ClientModel model,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(model);

        var client = await clientRepository.GetByIdAsync(model.Id, cancellationToken);
        if (client is null)
            return false;

        var clientWithSamePhone = await clientRepository.GetByPhoneAsync(model.Phone, cancellationToken);
        if (clientWithSamePhone is not null && clientWithSamePhone.Id != model.Id)
            return false;

        client.ChangeName(new PersonName(model.Name));
        client.ChangePhone(new Phone(model.Phone));

        return await clientRepository.UpdateAsync(client, cancellationToken);
    }

    public async Task<bool> DeleteModelAsync(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        var client = await clientRepository.GetByIdAsync(id, cancellationToken);
        return client is not null && await clientRepository.DeleteAsync(client, cancellationToken);
    }
}
