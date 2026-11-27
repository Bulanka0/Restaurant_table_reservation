using Restaurant.Domain.Entities;
using Restaurant.Domain.Exceptions;
using Restaurant.Tests.TestHelpers;
using Restaurant.ValueObjects;
using Xunit;

namespace Restaurant.Tests.Domain;

public class ClientTests
{
    [Fact]
    public void Constructor_SetsProperties()
    {
        var client = TestData.CreateClient();

        Assert.Equal(TestData.ClientName, client.Name.Value);
        Assert.Equal(TestData.ClientPhone, client.Phone.Value);
        Assert.NotEqual(Guid.Empty, client.Id);
    }

    [Fact]
    public void Constructor_WhenNameIsNull_Throws()
    {
        Assert.Throws<ArgumentNullValueException>(
            () => new Client(null!, new Phone(TestData.ClientPhone)));
    }

    [Fact]
    public void Constructor_WhenPhoneIsNull_Throws()
    {
        Assert.Throws<ArgumentNullValueException>(
            () => new Client(new PersonName(TestData.ClientName), null!));
    }

    [Fact]
    public void ChangeName_UpdatesName()
    {
        var client = TestData.CreateClient();

        client.ChangeName(new PersonName("Анна Петрова"));

        Assert.Equal("Анна Петрова", client.Name.Value);
    }

    [Fact]
    public void ChangePhone_UpdatesPhone()
    {
        var client = TestData.CreateClient();

        client.ChangePhone(new Phone("+79007654321"));

        Assert.Equal("+79007654321", client.Phone.Value);
    }

    [Fact]
    public void ChangeName_WhenNull_Throws()
    {
        var client = TestData.CreateClient();

        Assert.Throws<ArgumentNullValueException>(() => client.ChangeName(null!));
    }

    [Fact]
    public void ChangePhone_WhenNull_Throws()
    {
        var client = TestData.CreateClient();

        Assert.Throws<ArgumentNullValueException>(() => client.ChangePhone(null!));
    }

    [Fact]
    public void Reservations_AreEmptyByDefault()
    {
        var client = TestData.CreateClient();

        Assert.Empty(client.Reservations);
    }
}
