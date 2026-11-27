using AutoMapper;
using Moq;
using Restaurant.Application.Services;
using Restaurant.Domain.Entities;
using Restaurant.Domain.Repositories.Abstractions;
using Restaurant.Tests.TestHelpers;
using Xunit;

namespace Restaurant.Tests.Application;

public class ClientApplicationServiceTests
{
    private readonly Mock<IClientRepository> _repository = new();
    private readonly IMapper _mapper = MapperFactory.Create();

    private ClientApplicationService CreateService() => new(_repository.Object, _mapper);

    [Fact]
    public async Task GetModelsAsync_ReturnsMappedClients()
    {
        var first = TestData.CreateClient();
        var second = TestData.CreateClient("Анна Петрова", "+79007654321");
        _repository
            .Setup(repository => repository.GetAllAsync(It.IsAny<CancellationToken>(), true))
            .ReturnsAsync([first, second]);

        var models = await CreateService().GetModelsAsync();

        Assert.Equal(2, models.Count);
        Assert.Equal(first.Name.Value, models[0].Name);
        Assert.Equal(second.Phone.Value, models[1].Phone);
    }

    [Fact]
    public async Task GetModelByIdAsync_WhenFound_ReturnsModel()
    {
        var client = TestData.CreateClient();
        _repository
            .Setup(repository => repository.GetByIdAsync(client.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(client);

        var model = await CreateService().GetModelByIdAsync(client.Id);

        Assert.NotNull(model);
        Assert.Equal(client.Id, model.Id);
    }

    [Fact]
    public async Task GetModelByIdAsync_WhenNotFound_ReturnsNull()
    {
        _repository
            .Setup(repository => repository.GetByIdAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((Client?)null);

        var model = await CreateService().GetModelByIdAsync(Guid.NewGuid());

        Assert.Null(model);
    }

    [Fact]
    public async Task GetModelByPhoneAsync_WhenFound_ReturnsModel()
    {
        var client = TestData.CreateClient();
        _repository
            .Setup(repository => repository.GetByPhoneAsync(client.Phone.Value, It.IsAny<CancellationToken>()))
            .ReturnsAsync(client);

        var model = await CreateService().GetModelByPhoneAsync(client.Phone.Value);

        Assert.NotNull(model);
        Assert.Equal(client.Id, model.Id);
    }

    [Fact]
    public async Task GetModelByPhoneAsync_WhenNotFound_ReturnsNull()
    {
        _repository
            .Setup(repository => repository.GetByPhoneAsync(It.IsAny<string>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((Client?)null);

        var model = await CreateService().GetModelByPhoneAsync("+79999999999");

        Assert.Null(model);
    }

    [Fact]
    public async Task CreateModelAsync_WithUniquePhone_AddsClient()
    {
        var created = TestData.CreateClient();
        _repository
            .Setup(repository => repository.GetByPhoneAsync(TestData.ClientPhone, It.IsAny<CancellationToken>()))
            .ReturnsAsync((Client?)null);
        _repository
            .Setup(repository => repository.AddAsync(It.IsAny<Client>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(created);

        var model = await CreateService().CreateModelAsync(
            new(TestData.ClientName, TestData.ClientPhone));

        Assert.NotNull(model);
        Assert.Equal(created.Id, model.Id);
        _repository.Verify(
            repository => repository.AddAsync(It.IsAny<Client>(), It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Fact]
    public async Task CreateModelAsync_WithExistingPhone_ReturnsNull()
    {
        _repository
            .Setup(repository => repository.GetByPhoneAsync(TestData.ClientPhone, It.IsAny<CancellationToken>()))
            .ReturnsAsync(TestData.CreateClient());

        var model = await CreateService().CreateModelAsync(
            new(TestData.ClientName, TestData.ClientPhone));

        Assert.Null(model);
        _repository.Verify(
            repository => repository.AddAsync(It.IsAny<Client>(), It.IsAny<CancellationToken>()),
            Times.Never);
    }

    [Fact]
    public async Task CreateModelAsync_WhenAddReturnsNull_ReturnsNull()
    {
        _repository
            .Setup(repository => repository.GetByPhoneAsync(It.IsAny<string>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((Client?)null);
        _repository
            .Setup(repository => repository.AddAsync(It.IsAny<Client>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((Client?)null);

        var model = await CreateService().CreateModelAsync(
            new(TestData.ClientName, TestData.ClientPhone));

        Assert.Null(model);
    }

    [Fact]
    public async Task CreateModelAsync_WhenModelIsNull_Throws()
    {
        await Assert.ThrowsAsync<ArgumentNullException>(
            () => CreateService().CreateModelAsync(null!));
    }

    [Fact]
    public async Task UpdateModelAsync_WithValidData_UpdatesClient()
    {
        var client = TestData.CreateClient();
        _repository
            .Setup(repository => repository.GetByIdAsync(client.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(client);
        _repository
            .Setup(repository => repository.GetByPhoneAsync("+79007654321", It.IsAny<CancellationToken>()))
            .ReturnsAsync((Client?)null);
        _repository
            .Setup(repository => repository.UpdateAsync(client, It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);

        var result = await CreateService().UpdateModelAsync(
            new(client.Id, "Анна Петрова", "+79007654321"));

        Assert.True(result);
        Assert.Equal("Анна Петрова", client.Name.Value);
        Assert.Equal("+79007654321", client.Phone.Value);
    }

    [Fact]
    public async Task UpdateModelAsync_WhenClientNotFound_ReturnsFalse()
    {
        _repository
            .Setup(repository => repository.GetByIdAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((Client?)null);

        var result = await CreateService().UpdateModelAsync(
            new(Guid.NewGuid(), TestData.ClientName, TestData.ClientPhone));

        Assert.False(result);
    }

    [Fact]
    public async Task UpdateModelAsync_WhenPhoneBelongsToAnotherClient_ReturnsFalse()
    {
        var client = TestData.CreateClient();
        var other = TestData.CreateClient("Анна Петрова", "+79007654321");
        _repository
            .Setup(repository => repository.GetByIdAsync(client.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(client);
        _repository
            .Setup(repository => repository.GetByPhoneAsync("+79007654321", It.IsAny<CancellationToken>()))
            .ReturnsAsync(other);

        var result = await CreateService().UpdateModelAsync(
            new(client.Id, "Юлия Иванова", "+79007654321"));

        Assert.False(result);
        _repository.Verify(
            repository => repository.UpdateAsync(It.IsAny<Client>(), It.IsAny<CancellationToken>()),
            Times.Never);
    }

    [Fact]
    public async Task UpdateModelAsync_WhenModelIsNull_Throws()
    {
        await Assert.ThrowsAsync<ArgumentNullException>(
            () => CreateService().UpdateModelAsync(null!));
    }

    [Fact]
    public async Task DeleteModelAsync_WhenClientExists_DeletesClient()
    {
        var client = TestData.CreateClient();
        _repository
            .Setup(repository => repository.GetByIdAsync(client.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(client);
        _repository
            .Setup(repository => repository.DeleteAsync(client, It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);

        var result = await CreateService().DeleteModelAsync(client.Id);

        Assert.True(result);
    }

    [Fact]
    public async Task DeleteModelAsync_WhenClientNotFound_ReturnsFalse()
    {
        _repository
            .Setup(repository => repository.GetByIdAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((Client?)null);

        var result = await CreateService().DeleteModelAsync(Guid.NewGuid());

        Assert.False(result);
        _repository.Verify(
            repository => repository.DeleteAsync(It.IsAny<Client>(), It.IsAny<CancellationToken>()),
            Times.Never);
    }
}
