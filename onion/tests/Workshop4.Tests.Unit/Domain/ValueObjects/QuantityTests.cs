using FluentAssertions;
using Workshop4.Domain.ValueObjects;
using Xunit;

namespace Workshop4.Tests.Unit.Domain.ValueObjects;

public sealed class QuantityTests
{
    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void Constructor_ShouldThrow_WhenValueIsNotPositive(int value)
    {
        // Act
        Func<Quantity> act = () => new Quantity(value);

        // Assert
        act
            .Should()
            .ThrowExactly<ArgumentException>()
            .WithMessage("Quantity must be positive");
    }

    [Fact]
    public void Constructor_ShouldKeepValue_WhenValueIsOne()
    {
        // Arrange
        const int minimumValue = 1;

        // Act
        var quantity = new Quantity(minimumValue);

        // Assert
        quantity.Value.Should().Be(minimumValue);
    }
}
