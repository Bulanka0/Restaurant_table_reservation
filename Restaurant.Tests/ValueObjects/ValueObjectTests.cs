using Restaurant.ValueObjects.Base;
using Restaurant.ValueObjects.Exceptions;
using Xunit;

namespace Restaurant.Tests.ValueObjects;

public class ValueObjectTests
{
    [Fact]
    public void Constructor_WhenValidatorIsNull_Throws()
    {
        Assert.Throws<ValidatorNullException>(() => new TestValueObject(null, "value"));
    }

    [Fact]
    public void Constructor_SetsValue()
    {
        var valueObject = new TestValueObject(new PassThroughValidator(), "value");

        Assert.Equal("value", valueObject.Value);
    }

    [Fact]
    public void Equality_ComparesByTypeAndValue()
    {
        var first = new TestValueObject(new PassThroughValidator(), "value");
        var second = new TestValueObject(new PassThroughValidator(), "value");
        var differentValue = new TestValueObject(new PassThroughValidator(), "other");
        var differentType = new OtherValueObject(new PassThroughValidator(), "value");

        Assert.True(first.Equals(second));
        Assert.True(first.Equals((object)second));
        Assert.False(first.Equals(differentValue));
        Assert.False(first.Equals(differentType));
        Assert.False(first.Equals((object?)null));
        Assert.False(first.Equals("value"));
        Assert.True(first == second);
        Assert.False(first != second);
        Assert.True(first != differentValue);
    }

    [Fact]
    public void Equality_WithSameReference_ReturnsTrue()
    {
        var valueObject = new TestValueObject(new PassThroughValidator(), "value");

        Assert.True(valueObject.Equals(valueObject));
    }

    [Fact]
    public void Operators_HandleNulls()
    {
        var valueObject = new TestValueObject(new PassThroughValidator(), "value");
        TestValueObject? nullObject = null;

        Assert.False(nullObject == valueObject);
        Assert.True(nullObject != valueObject);
        Assert.True(nullObject == null);
    }

    [Fact]
    public void GetHashCode_IsBasedOnValue()
    {
        var first = new TestValueObject(new PassThroughValidator(), "value");
        var second = new TestValueObject(new PassThroughValidator(), "value");

        Assert.Equal(first.GetHashCode(), second.GetHashCode());
    }

    [Fact]
    public void ToString_ReturnsValue()
    {
        var valueObject = new TestValueObject(new PassThroughValidator(), "value");

        Assert.Equal("value", valueObject.ToString());
    }

    [Fact]
    public void ToString_WhenValueToStringReturnsNull_ReturnsTypeName()
    {
        var valueObject = new NullStringValueObject(
            new PassThroughNullStringValidator(),
            new NullToString());

        Assert.Equal(typeof(NullStringValueObject).ToString(), valueObject.ToString());
    }

    private sealed class TestValueObject(IValidator<string>? validator, string value)
        : ValueObject<string>(validator!, value);

    private sealed class OtherValueObject(IValidator<string>? validator, string value)
        : ValueObject<string>(validator!, value);

    private sealed class PassThroughValidator : IValidator<string>
    {
        public void Validate(string value)
        {
        }
    }

    private sealed class NullStringValueObject(IValidator<NullToString>? validator, NullToString value)
        : ValueObject<NullToString>(validator!, value);

    private sealed class PassThroughNullStringValidator : IValidator<NullToString>
    {
        public void Validate(NullToString value)
        {
        }
    }

    private sealed class NullToString
    {
        public override string? ToString() => null;
    }
}
