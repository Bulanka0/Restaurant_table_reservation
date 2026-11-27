using Restaurant.Application.Models.Base;

namespace Restaurant.Application.Models.Client;

public record class CreateClientModel(string Name, string Phone) : ICreateModel;
