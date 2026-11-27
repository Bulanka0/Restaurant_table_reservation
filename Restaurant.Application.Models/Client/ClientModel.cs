using Restaurant.Application.Models.Base;

namespace Restaurant.Application.Models.Client;

public record class ClientModel(Guid Id, string Name, string Phone) : IModel<Guid>;
