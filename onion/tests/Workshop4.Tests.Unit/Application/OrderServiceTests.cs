using FluentAssertions;
using Moq;
using Workshop4.Application.Abstractions.Persistence;
using Workshop4.Application.Abstractions.Persistence.Models;
using Workshop4.Application.Abstractions.Persistence.Queries;
using Workshop4.Application.Abstractions.Persistence.Repositories;
using Workshop4.Application.Contracts.Orders.Operations;
using Workshop4.Application.Services;
using Xunit;

namespace Workshop4.Tests.Unit.Application;

public sealed class OrderServiceTests
{
    private const long OrderId = 1;
    private const long ShopId = 2;
    private const long ItemId = 3;
    private const long CategoryId = 4;
    private const int Quantity = 5;
    private const decimal ItemPrice = 10m;

    private readonly Mock<IOrderRepository> _orders = new();
    private readonly Mock<IOrderItemRepository> _orderItems = new();
    private readonly Mock<IItemRepository> _items = new();
    private readonly Mock<IItemCategoryRepository> _categories = new();
    private readonly OrderService _service;

    public OrderServiceTests()
    {
        var context = new Mock<IPersistenceContext>();
        context.SetupGet(static context => context.Orders).Returns(_orders.Object);
        context.SetupGet(static context => context.OrderItems).Returns(_orderItems.Object);
        context.SetupGet(static context => context.Items).Returns(_items.Object);
        context.SetupGet(static context => context.ItemCategories).Returns(_categories.Object);

        _service = new OrderService(context.Object);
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

    [Fact]
    public void AddItem_ShouldFail_WhenStateDisallowsOperation()
    {
        // Arrange
        ReturnOrder(OrderStateModel.Completed);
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

    [Fact]
    public void AddItem_ShouldSucceed_WhenStateAllowsOperation()
    {
        // Arrange
        ReturnOrder(OrderStateModel.Pending);
        ReturnItem();

        _categories
            .Setup(repository => repository.Query(It.IsAny<ItemCategoryQuery>()))
            .Returns([new ItemCategoryModel(CategoryId, "Category")]);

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

    [Fact]
    public void StartProcessing_ShouldFail_WhenStateDisallowsOperation()
    {
        // Arrange
        ReturnOrder(OrderStateModel.Completed);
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

        VerifyOrderUpdated();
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

    [Fact]
    public void Complete_ShouldFail_WhenStateDisallowsOperation()
    {
        // Arrange
        ReturnOrder(OrderStateModel.Pending);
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

        VerifyOrderUpdated();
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

    [Fact]
    public void Cancel_ShouldFail_WhenStateDisallowsOperation()
    {
        // Arrange
        ReturnOrder(OrderStateModel.Completed);
        var request = new CancelOrder.Request(OrderId);

        // Act
        CancelOrder.Response result = _service.Cancel(request);

        // Assert
        result
            .Should()
            .BeOfType<CancelOrder.Response.Failure>();

        _orders.Verify(repository => repository.Update(It.IsAny<OrderModel>()), Times.Never);
    }

    [Fact]
    public void Cancel_ShouldSucceed_WhenStateAllowsOperation()
    {
        // Arrange
        ReturnOrder(OrderStateModel.Pending);
        var request = new CancelOrder.Request(OrderId);

        // Act
        CancelOrder.Response result = _service.Cancel(request);

        // Assert
        result
            .Should()
            .BeOfType<CancelOrder.Response.Success>();

        VerifyOrderUpdated();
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

    private void VerifyOrderUpdated()
    {
        _orders.Verify(
            repository => repository.Update(It.Is<OrderModel>(order => order.Id == OrderId && order.ShopId == ShopId)),
            Times.Once);
    }
}
