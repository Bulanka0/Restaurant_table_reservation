using Restaurant.ValueObjects;
using Restaurant.ValueObjects.Exceptions;
using Xunit;

namespace Restaurant.Tests.ValueObjects;

public class PhoneTests
{
    [Theory]
    [InlineData("+79001234567")]
    [InlineData("89001234567")]
    [InlineData("79001234567")]
    public void Constructor_WithValidPhone_IsValid(string value)
    {
        var phone = new Phone(value);

        Assert.Equal(value, phone.Value);
        Assert.Equal(value, phone.ToString());
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void Constructor_WhenEmpty_Throws(string? value)
    {
        Assert.Throws<ArgumentNullOrWhiteSpaceException>(() => new Phone(value!));
    }

    [Theory]
    [InlineData("123")]
    [InlineData("+1234567890")]
    [InlineData("99001234567")]
    [InlineData("890012345678")]
    public void Constructor_WithInvalidFormat_Throws(string value)
    {
        Assert.Throws<InvalidPhoneException>(() => new Phone(value));
    }

    [Fact]
    public void Equality_ComparesByValue()
    {
        var first = new Phone("+79001234567");
        var second = new Phone("+79001234567");

        Assert.Equal(first, second);
        Assert.True(first == second);
        Assert.False(first != second);
        Assert.Equal(first.GetHashCode(), second.GetHashCode());
    }

    [Fact]
    public void Equality_WithDifferentValue_ReturnsFalse()
    {
        var first = new Phone("+79001234567");
        var second = new Phone("+79007654321");

        Assert.NotEqual(first, second);
        Assert.False(first == second);
    }
}
