using FluentAssertions;
using Moq;
using Workshop4.Domain.Items;
using Workshop4.Domain.Orders;
using Workshop4.Domain.Orders.Results;
using Workshop4.Domain.Orders.States;
using Workshop4.Domain.Shops;
using Workshop4.Domain.ValueObjects;
using Xunit;

namespace Workshop4.Tests.Unit.Domain;

public sealed class OrderTests
{
    [Fact]
    public void AddItem_ShouldSucceedAndKeepSameState_WhenStateIsPending()
    {
        // Arrange
        var initialState = new PendingOrderState();
        Order order = CreateOrder(initialState);
        var itemId = new ItemId(3);
        var quantity = new Quantity(4);

        // Act
        AddOrderItemResult result = order.AddItem(itemId, quantity);

        // Assert
        OrderItem orderItem = result
            .Should()
            .BeOfType<AddOrderItemResult.Success>()
            .Which.OrderItem;

        orderItem.OrderId.Should().Be(order.Id);
        orderItem.ItemId.Should().Be(itemId);
        orderItem.Quantity.Should().Be(quantity);
        order.State.Should().BeSameAs(initialState);
    }

    [Theory]
    [InlineData(OrderState.Processing)]
    [InlineData(OrderState.Completed)]
    [InlineData(OrderState.Cancelled)]
    public void AddItem_ShouldFailAndKeepSameState_WhenStateDisallowsAdding(OrderState state)
    {
        // Arrange
        IOrderState initialState = CreateState(state);
        Order order = CreateOrder(initialState);
        var itemId = new ItemId(3);
        var quantity = new Quantity(4);

        // Act
        AddOrderItemResult result = order.AddItem(itemId, quantity);

        // Assert
        result.Should().Be(new AddOrderItemResult.Failure($"Cannot add item in {state} state"));
        order.State.Should().BeSameAs(initialState);
    }

    [Fact]
    public void StartProcessing_ShouldChangeStateToProcessing_WhenStateIsPending()
    {
        // Arrange
        Order order = CreateOrder(new PendingOrderState());

        // Act
        StartOrderProcessingResult result = order.StartProcessing();

        // Assert
        result.Should().BeOfType<StartOrderProcessingResult.Success>();
        order.State.State.Should().Be(OrderState.Processing);
    }

    [Theory]
    [InlineData(OrderState.Processing)]
    [InlineData(OrderState.Completed)]
    [InlineData(OrderState.Cancelled)]
    public void StartProcessing_ShouldFailAndKeepSameState_WhenStateDisallowsProcessing(OrderState state)
    {
        // Arrange
        IOrderState initialState = CreateState(state);
        Order order = CreateOrder(initialState);

        // Act
        StartOrderProcessingResult result = order.StartProcessing();

        // Assert
        result.Should().Be(new StartOrderProcessingResult.Failure($"Cannot start processing in {state} state"));
        order.State.Should().BeSameAs(initialState);
    }

    [Fact]
    public void Complete_ShouldChangeStateToCompleted_WhenStateIsProcessing()
    {
        // Arrange
        Order order = CreateOrder(new ProcessingOrderState());

        // Act
        CompleteOrderResult result = order.Complete();

        // Assert
        result.Should().BeOfType<CompleteOrderResult.Success>();
        order.State.State.Should().Be(OrderState.Completed);
    }

    [Theory]
    [InlineData(OrderState.Pending)]
    [InlineData(OrderState.Completed)]
    [InlineData(OrderState.Cancelled)]
    public void Complete_ShouldFailAndKeepSameState_WhenStateDisallowsCompletion(OrderState state)
    {
        // Arrange
        IOrderState initialState = CreateState(state);
        Order order = CreateOrder(initialState);

        // Act
        CompleteOrderResult result = order.Complete();

        // Assert
        result.Should().Be(new CompleteOrderResult.Failure($"Cannot complete in {state} state"));
        order.State.Should().BeSameAs(initialState);
    }

    [Theory]
    [InlineData(OrderState.Pending)]
    [InlineData(OrderState.Processing)]
    public void Cancel_ShouldChangeStateToCancelled_WhenStateAllowsCancellation(OrderState state)
    {
        // Arrange
        Order order = CreateOrder(CreateState(state));

        // Act
        CancelOrderResult result = order.Cancel();

        // Assert
        result.Should().BeOfType<CancelOrderResult.Success>();
        order.State.State.Should().Be(OrderState.Cancelled);
    }

    [Theory]
    [InlineData(OrderState.Completed)]
    [InlineData(OrderState.Cancelled)]
    public void Cancel_ShouldFailAndKeepSameState_WhenStateDisallowsCancellation(OrderState state)
    {
        // Arrange
        IOrderState initialState = CreateState(state);
        Order order = CreateOrder(initialState);

        // Act
        CancelOrderResult result = order.Cancel();

        // Assert
        result.Should().Be(new CancelOrderResult.Failure($"Cannot cancel in {state} state"));
        order.State.Should().BeSameAs(initialState);
    }

    [Fact]
    public void AddItem_ShouldSucceed_WhenStateAllowsAdding()
    {
        // Arrange
        var state = new Mock<IOrderState>(MockBehavior.Strict);

        state
            .Setup(value => value.CanAddItem())
            .Returns(true);

        Order order = CreateOrder(state.Object);
        var itemId = new ItemId(3);
        var quantity = new Quantity(4);

        // Act
        AddOrderItemResult result = order.AddItem(itemId, quantity);

        // Assert
        result.Should().BeOfType<AddOrderItemResult.Success>();
    }

    [Fact]
    public void StartProcessing_ShouldSucceed_WhenStateAllowsProcessing()
    {
        // Arrange
        var state = new Mock<IOrderState>(MockBehavior.Strict);

        state
            .Setup(value => value.CanStartProcessing())
            .Returns(true);

        Order order = CreateOrder(state.Object);

        // Act
        StartOrderProcessingResult result = order.StartProcessing();

        // Assert
        result.Should().BeOfType<StartOrderProcessingResult.Success>();
    }

    private static Order CreateOrder(IOrderState state)
        => new(
            new OrderId(1),
            new ShopId(2),
            state);

    private static IOrderState CreateState(OrderState state) => state switch
    {
        OrderState.Pending => new PendingOrderState(),
        OrderState.Processing => new ProcessingOrderState(),
        OrderState.Completed => new CompletedOrderState(),
        OrderState.Cancelled => new CancelledOrderState(),
        _ => throw new ArgumentOutOfRangeException(
            nameof(state),
            state,
            "Unknown order state."),
    };
}
