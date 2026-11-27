using Restaurant.ValueObjects;
using Restaurant.ValueObjects.Exceptions;
using Restaurant.ValueObjects.Validators;
using Xunit;

namespace Restaurant.Tests.ValueObjects;

public class PersonNameTests
{
    [Fact]
    public void Constructor_SetsValue()
    {
        var name = new PersonName("Юлия Иванова");

        Assert.Equal("Юлия Иванова", name.Value);
        Assert.Equal("Юлия Иванова", name.ToString());
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void Constructor_WhenValueIsEmpty_Throws(string? value)
    {
        Assert.Throws<ArgumentNullOrWhiteSpaceException>(() => new PersonName(value!));
    }

    [Fact]
    public void Constructor_WhenTooShort_Throws()
    {
        Assert.Throws<PersonNameTooShortException>(() => new PersonName("А"));
    }

    [Fact]
    public void Constructor_WhenTooLong_Throws()
    {
        var value = new string('А', PersonNameValidator.MaxLength + 1);

        Assert.Throws<PersonNameTooLongException>(() => new PersonName(value));
    }

    [Theory]
    [InlineData(2)]
    [InlineData(100)]
    public void Constructor_WithBoundaryLength_IsValid(int length)
    {
        var value = new string('А', length);

        var name = new PersonName(value);

        Assert.Equal(value, name.Value);
    }

    [Fact]
    public void Equality_ComparesByValue()
    {
        var first = new PersonName("Юлия");
        var second = new PersonName("Юлия");

        Assert.Equal(first, second);
        Assert.True(first == second);
        Assert.False(first != second);
        Assert.Equal(first.GetHashCode(), second.GetHashCode());
    }

    [Fact]
    public void Equality_WithDifferentValue_ReturnsFalse()
    {
        var first = new PersonName("Юлия");
        var second = new PersonName("Анна");

        Assert.NotEqual(first, second);
        Assert.False(first == second);
        Assert.True(first != second);
    }
}
