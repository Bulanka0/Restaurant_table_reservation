using Restaurant.Domain.Entities.Base;
using Xunit;

namespace Restaurant.Tests.Domain;

public class EntityTests
{
    [Fact]
    public void Equality_ComparesByIdAndType()
    {
        var first = new TestEntity(1);
        var sameId = new TestEntity(1);
        var differentId = new TestEntity(2);
        var differentType = new OtherTestEntity(1);

        Assert.True(first.Equals(sameId));
        Assert.True(first.Equals((object)sameId));
        Assert.False(first.Equals(differentId));
        Assert.False(first.Equals(differentType));
        Assert.False(first.Equals((object?)null));
        Assert.False(first.Equals("entity"));
        Assert.True(first == sameId);
        Assert.False(first != sameId);
        Assert.True(first != differentId);
    }

    [Fact]
    public void Equality_WithSameReference_ReturnsTrue()
    {
        var entity = new TestEntity(1);

        Assert.True(entity.Equals(entity));
    }

    [Fact]
    public void Operators_HandleNulls()
    {
        var entity = new TestEntity(1);
        TestEntity? nullEntity = null;

        Assert.False(nullEntity == entity);
        Assert.True(nullEntity != entity);
        Assert.True(nullEntity == null);
    }

    [Fact]
    public void GetHashCode_IsBasedOnId()
    {
        var first = new TestEntity(1);
        var second = new TestEntity(1);

        Assert.Equal(first.GetHashCode(), second.GetHashCode());
    }

    private sealed class TestEntity(int id) : Entity<int>(id);

    private sealed class OtherTestEntity(int id) : Entity<int>(id);
}
