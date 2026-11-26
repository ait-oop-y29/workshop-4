using FluentAssertions;
using Moq;
using Workshop4.Application.Orders;
using Workshop4.Application.Orders.Operations;
using Workshop4.Infrastructure.Persistence;
using Workshop4.Infrastructure.Persistence.Models;
using Workshop4.Infrastructure.Persistence.Queries;
using Workshop4.Infrastructure.Persistence.Repositories;
using Xunit;

namespace Workshop4.Tests.Unit.Application;

public sealed class OrderServiceTests
{
    private const long OrderId = 1;
    private const long ShopId = 2;
    private const long ItemId = 3;
    private const long CategoryId = 4;
    private const long OrderItemId = 5;
    private const int Quantity = 1;
    private const decimal ItemPrice = 10m;

    private readonly Mock<IOrderRepository> _orders = new();
    private readonly Mock<IOrderItemRepository> _orderItems = new();
    private readonly Mock<IItemRepository> _items = new();
    private readonly Mock<IItemCategoryRepository> _categories = new();
    private readonly OrderService _service;

    public OrderServiceTests()
    {
        var serviceProvider = new Mock<IServiceProvider>();

        serviceProvider
            .Setup(static provider => provider.GetService(typeof(IOrderRepository)))
            .Returns(_orders.Object);

        serviceProvider
            .Setup(static provider => provider.GetService(typeof(IOrderItemRepository)))
            .Returns(_orderItems.Object);

        serviceProvider
            .Setup(static provider => provider.GetService(typeof(IItemRepository)))
            .Returns(_items.Object);

        serviceProvider
            .Setup(static provider => provider.GetService(typeof(IItemCategoryRepository)))
            .Returns(_categories.Object);

        _service = new OrderService(new PersistenceContext(serviceProvider.Object));
    }

    [Fact]
    public void AddItem_ShouldFail_WhenOrderIsNotFound()
    {
        // Arrange
        ReturnOrders();

        var request = new AddOrderItem.Request(
            OrderId,
            ItemId,
            Quantity);

        // Act
        AddOrderItem.Response result = _service.AddItem(request);

        // Assert
        result
            .Should()
            .Be(new AddOrderItem.Response.Failure("Order not found"));

        _orderItems.Verify(repository => repository.Add(It.IsAny<OrderItemCreateModel>()), Times.Never);
    }

    [Theory]
    [InlineData(OrderStateModel.Processing)]
    [InlineData(OrderStateModel.Completed)]
    [InlineData(OrderStateModel.Cancelled)]
    public void AddItem_ShouldFail_WhenStateDisallowsOperation(OrderStateModel state)
    {
        // Arrange
        ReturnOrder(state);
        ReturnItem();

        var request = new AddOrderItem.Request(
            OrderId,
            ItemId,
            Quantity);

        // Act
        AddOrderItem.Response result = _service.AddItem(request);

        // Assert
        result
            .Should()
            .BeOfType<AddOrderItem.Response.Failure>();

        _orderItems.Verify(repository => repository.Add(It.IsAny<OrderItemCreateModel>()), Times.Never);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void AddItem_ShouldThrow_WhenQuantityIsNotPositive(int quantity)
    {
        // Arrange
        ReturnOrder(OrderStateModel.Pending);
        ReturnItem();
        ReturnCategory();

        var request = new AddOrderItem.Request(
            OrderId,
            ItemId,
            quantity);

        // Act
        Action act = () => _service.AddItem(request);

        // Assert
        act
            .Should()
            .ThrowExactly<ArgumentException>()
            .WithMessage("Quantity must be positive");

        _orderItems.Verify(repository => repository.Add(It.IsAny<OrderItemCreateModel>()), Times.Never);
    }

    [Fact]
    public void AddItem_ShouldSucceed_WhenStateAllowsOperation()
    {
        // Arrange
        ReturnOrder(OrderStateModel.Pending);
        ReturnItem();
        ReturnCategory();

        var request = new AddOrderItem.Request(
            OrderId,
            ItemId,
            Quantity);

        // Act
        AddOrderItem.Response result = _service.AddItem(request);

        // Assert
        result
            .Should()
            .BeOfType<AddOrderItem.Response.Success>();

        _orderItems.Verify(
            repository => repository.Add(new OrderItemCreateModel(
                OrderId,
                ItemId,
                Quantity)),
            Times.Once);
    }

    [Fact]
    public void StartProcessing_ShouldFail_WhenOrderIsNotFound()
    {
        // Arrange
        ReturnOrders();
        var request = new StartOrderProcessing.Request(OrderId);

        // Act
        StartOrderProcessing.Response result = _service.StartProcessing(request);

        // Assert
        result
            .Should()
            .Be(new StartOrderProcessing.Response.Failure("Order not found"));

        _orders.Verify(repository => repository.Update(It.IsAny<OrderModel>()), Times.Never);
    }

    [Theory]
    [InlineData(OrderStateModel.Processing)]
    [InlineData(OrderStateModel.Completed)]
    [InlineData(OrderStateModel.Cancelled)]
    public void StartProcessing_ShouldFail_WhenStateDisallowsOperation(OrderStateModel state)
    {
        // Arrange
        ReturnOrder(state);
        var request = new StartOrderProcessing.Request(OrderId);

        // Act
        StartOrderProcessing.Response result = _service.StartProcessing(request);

        // Assert
        result
            .Should()
            .BeOfType<StartOrderProcessing.Response.Failure>();

        _orders.Verify(repository => repository.Update(It.IsAny<OrderModel>()), Times.Never);
    }

    [Fact]
    public void StartProcessing_ShouldSucceed_WhenStateAllowsOperation()
    {
        // Arrange
        ReturnOrder(OrderStateModel.Pending);
        var request = new StartOrderProcessing.Request(OrderId);

        // Act
        StartOrderProcessing.Response result = _service.StartProcessing(request);

        // Assert
        result
            .Should()
            .BeOfType<StartOrderProcessing.Response.Success>();

        VerifyOrderUpdated(OrderStateModel.Processing);
    }

    [Fact]
    public void Complete_ShouldFail_WhenOrderIsNotFound()
    {
        // Arrange
        ReturnOrders();
        var request = new CompleteOrder.Request(OrderId);

        // Act
        CompleteOrder.Response result = _service.Complete(request);

        // Assert
        result
            .Should()
            .Be(new CompleteOrder.Response.Failure("Order not found"));

        _orders.Verify(repository => repository.Update(It.IsAny<OrderModel>()), Times.Never);
    }

    [Theory]
    [InlineData(OrderStateModel.Pending)]
    [InlineData(OrderStateModel.Completed)]
    [InlineData(OrderStateModel.Cancelled)]
    public void Complete_ShouldFail_WhenStateDisallowsOperation(OrderStateModel state)
    {
        // Arrange
        ReturnOrder(state);
        var request = new CompleteOrder.Request(OrderId);

        // Act
        CompleteOrder.Response result = _service.Complete(request);

        // Assert
        result
            .Should()
            .BeOfType<CompleteOrder.Response.Failure>();

        _orders.Verify(repository => repository.Update(It.IsAny<OrderModel>()), Times.Never);
    }

    [Fact]
    public void Complete_ShouldSucceed_WhenStateAllowsOperation()
    {
        // Arrange
        ReturnOrder(OrderStateModel.Processing);
        var request = new CompleteOrder.Request(OrderId);

        // Act
        CompleteOrder.Response result = _service.Complete(request);

        // Assert
        result
            .Should()
            .BeOfType<CompleteOrder.Response.Success>();

        VerifyOrderUpdated(OrderStateModel.Completed);
    }

    [Fact]
    public void Cancel_ShouldFail_WhenOrderIsNotFound()
    {
        // Arrange
        ReturnOrders();
        var request = new CancelOrder.Request(OrderId);

        // Act
        CancelOrder.Response result = _service.Cancel(request);

        // Assert
        result
            .Should()
            .Be(new CancelOrder.Response.Failure("Order not found"));

        _orders.Verify(repository => repository.Update(It.IsAny<OrderModel>()), Times.Never);
    }

    [Theory]
    [InlineData(OrderStateModel.Completed)]
    [InlineData(OrderStateModel.Cancelled)]
    public void Cancel_ShouldFail_WhenStateDisallowsOperation(OrderStateModel state)
    {
        // Arrange
        ReturnOrder(state);
        var request = new CancelOrder.Request(OrderId);

        // Act
        CancelOrder.Response result = _service.Cancel(request);

        // Assert
        result
            .Should()
            .BeOfType<CancelOrder.Response.Failure>();

        _orders.Verify(repository => repository.Update(It.IsAny<OrderModel>()), Times.Never);
    }

    [Theory]
    [InlineData(OrderStateModel.Pending)]
    [InlineData(OrderStateModel.Processing)]
    public void Cancel_ShouldSucceed_WhenStateAllowsOperation(OrderStateModel state)
    {
        // Arrange
        ReturnOrder(state);
        var request = new CancelOrder.Request(OrderId);

        // Act
        CancelOrder.Response result = _service.Cancel(request);

        // Assert
        result
            .Should()
            .BeOfType<CancelOrder.Response.Success>();

        VerifyOrderUpdated(OrderStateModel.Cancelled);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void GetDetails_ShouldThrow_WhenPersistedQuantityIsNotPositive(int quantity)
    {
        // Arrange
        ReturnOrder(OrderStateModel.Pending);
        ReturnItem();
        ReturnCategory();
        ReturnOrderItem(quantity);
        var request = new GetOrderDetails.Request(OrderId);

        // Act
        Action act = () => _service.GetDetails(request);

        // Assert
        act
            .Should()
            .ThrowExactly<ArgumentException>()
            .WithMessage("Quantity must be positive");
    }

    [Fact]
    public void GetDetails_ShouldSucceed_WhenPersistedQuantityIsOne()
    {
        // Arrange
        ReturnOrder(OrderStateModel.Pending);
        ReturnItem();
        ReturnCategory();
        ReturnOrderItem(Quantity);
        var request = new GetOrderDetails.Request(OrderId);

        // Act
        GetOrderDetails.Response result = _service.GetDetails(request);

        // Assert
        GetOrderDetails.Response.Success success = result
            .Should()
            .BeOfType<GetOrderDetails.Response.Success>()
            .Which;

        success.Order.Items
            .Should()
            .ContainSingle(item => item.Quantity == Quantity);
    }

    private void ReturnOrder(OrderStateModel state)
    {
        ReturnOrders(new OrderModel(
            OrderId,
            ShopId,
            state));
    }

    private void ReturnOrders(params OrderModel[] orders)
    {
        _orders
            .Setup(repository => repository.Query(It.IsAny<OrderQuery>()))
            .Returns(orders);
    }

    private void ReturnItem()
    {
        _items
            .Setup(repository => repository.Query(It.IsAny<ItemQuery>()))
            .Returns([new ItemModel(
                ItemId,
                "Item",
                CategoryId,
                ItemPrice)]);
    }

    private void ReturnCategory()
    {
        _categories
            .Setup(repository => repository.Query(It.IsAny<ItemCategoryQuery>()))
            .Returns([new ItemCategoryModel(CategoryId, "Category")]);
    }

    private void ReturnOrderItem(int quantity)
    {
        _orderItems
            .Setup(repository => repository.Query(It.IsAny<OrderItemQuery>()))
            .Returns([new OrderItemModel(
                OrderItemId,
                OrderId,
                ItemId,
                quantity)]);
    }

    private void VerifyOrderUpdated(OrderStateModel state)
    {
        _orders.Verify(
            repository => repository.Update(new OrderModel(
                OrderId,
                ShopId,
                state)),
            Times.Once);
    }
}
