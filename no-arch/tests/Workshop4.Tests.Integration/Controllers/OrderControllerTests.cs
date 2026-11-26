using System.Data;
using FluentAssertions;
using Microsoft.AspNetCore.Mvc;
using Npgsql;
using Workshop4.Controllers;
using Workshop4.Dto;
using Workshop4.Models;
using Xunit;

namespace Workshop4.Tests.Integration.Controllers;

public sealed class OrderControllerTests(OrdersPostgresFixture database) : IClassFixture<OrdersPostgresFixture>
{
    private const long MissingOrderId = long.MaxValue;
    private const int MinimumQuantity = 1;
    private const decimal ItemPrice = 10m;

    private readonly OrderController _controller = new(database.DataSource);

    [Fact]
    public void GetDetails_ShouldReturnItemsAndTotal_WhenOrderWasCreatedThroughControllers()
    {
        // Arrange
        var itemController = new ItemController(database.DataSource);
        var shopController = new ShopController(database.DataSource);
        ItemCategoryDto category = AssertOk(itemController.CreateItemCategory("Category"));
        ItemDto item = AssertOk(itemController.CreateItem(new CreateItemRequest
        {
            Name = "Item",
            CategoryId = category.Id,
            Price = ItemPrice,
        }));

        ShopDto shop = AssertOk(shopController.CreateShop("Shop"));
        var addItemRequest = new AddItemRequest { ItemId = item.Id, Quantity = MinimumQuantity };
        AssertOk(shopController.AddItem(shop.Id, addItemRequest));
        OrderDto order = AssertOk(_controller.Create(shop.Id));
        AssertOk(_controller.AddItem(order.Id, addItemRequest));

        // Act
        ActionResult<OrderDetailsDto> result = _controller.GetDetails(order.Id);

        // Assert
        OrderDetailsDto details = AssertOk(result);

        details.Items
            .Should()
            .ContainSingle()
            .Which.Should()
            .Be(new OrderItemDto(
                order.Id,
                item,
                MinimumQuantity));

        details.TotalCost
            .Should()
            .Be(ItemPrice);
    }

    [Fact]
    public void AddItem_ShouldFail_WhenOrderIsNotFound()
    {
        // Arrange
        var request = new AddItemRequest { ItemId = MissingOrderId, Quantity = MinimumQuantity };

        // Act
        ActionResult<OrderItemDto> result = _controller.AddItem(MissingOrderId, request);

        // Assert
        AssertBadRequest(result, "Order not found");
    }

    [Theory]
    [InlineData(OrderStateModel.Processing)]
    [InlineData(OrderStateModel.Completed)]
    [InlineData(OrderStateModel.Cancelled)]
    public void AddItem_ShouldFail_WhenStateDisallowsOperation(OrderStateModel state)
    {
        // Arrange
        long orderId = InsertOrder(state);
        long itemId = InsertItem();
        var request = new AddItemRequest { ItemId = itemId, Quantity = MinimumQuantity };

        // Act
        ActionResult<OrderItemDto> result = _controller.AddItem(orderId, request);

        // Assert
        AssertBadRequest(result, $"Cannot add item in {state} state");

        LoadOrderItems(orderId)
            .Should()
            .BeEmpty();
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void AddItem_ShouldThrow_WhenQuantityIsNotPositive(int quantity)
    {
        // Arrange
        long orderId = InsertOrder(OrderStateModel.Pending);
        long itemId = InsertItem();
        var request = new AddItemRequest { ItemId = itemId, Quantity = quantity };

        // Act
        Action act = () => _controller.AddItem(orderId, request);

        // Assert
        act
            .Should()
            .ThrowExactly<ArgumentException>()
            .WithMessage("Quantity must be positive");

        LoadOrderItems(orderId)
            .Should()
            .BeEmpty();
    }

    [Fact]
    public void AddItem_ShouldSucceed_WhenStateAllowsOperation()
    {
        // Arrange
        long orderId = InsertOrder(OrderStateModel.Pending);
        long itemId = InsertItem();
        var request = new AddItemRequest { ItemId = itemId, Quantity = MinimumQuantity };

        // Act
        ActionResult<OrderItemDto> result = _controller.AddItem(orderId, request);

        // Assert
        AssertOk(result);

        OrderLine orderItem = LoadOrderItems(orderId)
            .Should()
            .ContainSingle()
            .Which;

        orderItem.ItemId
            .Should()
            .Be(itemId);

        orderItem.Quantity
            .Should()
            .Be(MinimumQuantity);
    }

    [Fact]
    public void StartProcessing_ShouldFail_WhenOrderIsNotFound()
    {
        // Act
        ActionResult<OrderDto> result = _controller.StartProcessing(MissingOrderId);

        // Assert
        AssertBadRequest(result, "Order not found");

        LoadOrderState(MissingOrderId)
            .Should()
            .BeNull();
    }

    [Theory]
    [InlineData(OrderStateModel.Processing)]
    [InlineData(OrderStateModel.Completed)]
    [InlineData(OrderStateModel.Cancelled)]
    public void StartProcessing_ShouldFail_WhenStateDisallowsOperation(OrderStateModel state)
    {
        // Arrange
        long orderId = InsertOrder(state);

        // Act
        ActionResult<OrderDto> result = _controller.StartProcessing(orderId);

        // Assert
        AssertBadRequest(result, $"Cannot start processing in {state} state");

        LoadOrderState(orderId)
            .Should()
            .Be(state);
    }

    [Fact]
    public void StartProcessing_ShouldSucceed_WhenStateAllowsOperation()
    {
        // Arrange
        long orderId = InsertOrder(OrderStateModel.Pending);

        // Act
        ActionResult<OrderDto> result = _controller.StartProcessing(orderId);

        // Assert
        AssertOk(result);

        LoadOrderState(orderId)
            .Should()
            .Be(OrderStateModel.Processing);
    }

    [Fact]
    public void Complete_ShouldFail_WhenOrderIsNotFound()
    {
        // Act
        ActionResult<OrderDto> result = _controller.Complete(MissingOrderId);

        // Assert
        AssertBadRequest(result, "Order not found");

        LoadOrderState(MissingOrderId)
            .Should()
            .BeNull();
    }

    [Theory]
    [InlineData(OrderStateModel.Pending)]
    [InlineData(OrderStateModel.Completed)]
    [InlineData(OrderStateModel.Cancelled)]
    public void Complete_ShouldFail_WhenStateDisallowsOperation(OrderStateModel state)
    {
        // Arrange
        long orderId = InsertOrder(state);

        // Act
        ActionResult<OrderDto> result = _controller.Complete(orderId);

        // Assert
        AssertBadRequest(result, $"Cannot complete in {state} state");

        LoadOrderState(orderId)
            .Should()
            .Be(state);
    }

    [Fact]
    public void Complete_ShouldSucceed_WhenStateAllowsOperation()
    {
        // Arrange
        long orderId = InsertOrder(OrderStateModel.Processing);

        // Act
        ActionResult<OrderDto> result = _controller.Complete(orderId);

        // Assert
        AssertOk(result);

        LoadOrderState(orderId)
            .Should()
            .Be(OrderStateModel.Completed);
    }

    [Fact]
    public void Cancel_ShouldFail_WhenOrderIsNotFound()
    {
        // Act
        ActionResult<OrderDto> result = _controller.Cancel(MissingOrderId);

        // Assert
        AssertBadRequest(result, "Order not found");

        LoadOrderState(MissingOrderId)
            .Should()
            .BeNull();
    }

    [Theory]
    [InlineData(OrderStateModel.Completed)]
    [InlineData(OrderStateModel.Cancelled)]
    public void Cancel_ShouldFail_WhenStateDisallowsOperation(OrderStateModel state)
    {
        // Arrange
        long orderId = InsertOrder(state);

        // Act
        ActionResult<OrderDto> result = _controller.Cancel(orderId);

        // Assert
        AssertBadRequest(result, $"Cannot cancel in {state} state");

        LoadOrderState(orderId)
            .Should()
            .Be(state);
    }

    [Theory]
    [InlineData(OrderStateModel.Pending)]
    [InlineData(OrderStateModel.Processing)]
    public void Cancel_ShouldSucceed_WhenStateAllowsOperation(OrderStateModel state)
    {
        // Arrange
        long orderId = InsertOrder(state);

        // Act
        ActionResult<OrderDto> result = _controller.Cancel(orderId);

        // Assert
        AssertOk(result);

        LoadOrderState(orderId)
            .Should()
            .Be(OrderStateModel.Cancelled);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void GetDetails_ShouldThrow_WhenPersistedQuantityIsNotPositive(int quantity)
    {
        // Arrange
        long orderId = InsertOrder(OrderStateModel.Pending);
        long itemId = InsertItem();

        InsertOrderItem(
            orderId,
            itemId,
            quantity);

        // Act
        Action act = () => _controller.GetDetails(orderId);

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
        long orderId = InsertOrder(OrderStateModel.Pending);
        long itemId = InsertItem();

        InsertOrderItem(
            orderId,
            itemId,
            MinimumQuantity);

        // Act
        ActionResult<OrderDetailsDto> result = _controller.GetDetails(orderId);

        // Assert
        OrderDetailsDto details = AssertOk(result);

        details.Items
            .Should()
            .ContainSingle(item => item.Quantity == MinimumQuantity);
    }

    private long InsertOrder(OrderStateModel state)
    {
        const string sql = """
        WITH shop AS (
            INSERT INTO shops (name)
            VALUES ('Shop')
            RETURNING shop_id
        )
        INSERT INTO orders (shop_id, state)
        SELECT shop_id, @state FROM shop
        RETURNING order_id
        """;

        using NpgsqlCommand command = database.DataSource.CreateCommand(sql);
        command.Parameters.Add(new NpgsqlParameter<OrderStateModel>("state", state));

        return command.ExecuteScalar() is long orderId
            ? orderId
            : throw new InvalidOperationException("Inserting a test order returned no ID.");
    }

    private long InsertItem()
    {
        const string sql = """
        WITH category AS (
            INSERT INTO item_categories (name)
            VALUES ('Category')
            RETURNING item_category_id
        )
        INSERT INTO items (name, item_category_id, price)
        SELECT 'Item', item_category_id, @price FROM category
        RETURNING item_id
        """;

        using NpgsqlCommand command = database.DataSource.CreateCommand(sql);
        command.Parameters.Add(new NpgsqlParameter<decimal>("price", ItemPrice));

        return command.ExecuteScalar() is long itemId
            ? itemId
            : throw new InvalidOperationException("Inserting a test item returned no ID.");
    }

    private void InsertOrderItem(long orderId, long itemId, int quantity)
    {
        const string sql = """
        INSERT INTO order_items (order_id, item_id, quantity)
        VALUES (@order_id, @item_id, @quantity)
        """;

        using NpgsqlCommand command = database.DataSource.CreateCommand(sql);
        command.Parameters.Add(new NpgsqlParameter<long>("order_id", orderId));
        command.Parameters.Add(new NpgsqlParameter<long>("item_id", itemId));
        command.Parameters.Add(new NpgsqlParameter<int>("quantity", quantity));
        command.ExecuteNonQuery();
    }

    private OrderStateModel? LoadOrderState(long orderId)
    {
        const string sql = """
        SELECT state
        FROM orders
        WHERE order_id = @order_id
        """;

        using NpgsqlCommand command = database.DataSource.CreateCommand(sql);
        command.Parameters.Add(new NpgsqlParameter<long>("order_id", orderId));

        using NpgsqlDataReader reader = command.ExecuteReader();

        return reader.Read() ? reader.GetFieldValue<OrderStateModel>("state") : null;
    }

    private IEnumerable<OrderLine> LoadOrderItems(long orderId)
    {
        const string sql = """
        SELECT item_id, quantity
        FROM order_items
        WHERE order_id = @order_id
        """;

        using NpgsqlCommand command = database.DataSource.CreateCommand(sql);
        command.Parameters.Add(new NpgsqlParameter<long>("order_id", orderId));

        using NpgsqlDataReader reader = command.ExecuteReader();

        while (reader.Read())
        {
            yield return new OrderLine(reader.GetInt64("item_id"), reader.GetInt32("quantity"));
        }
    }

    private static T AssertOk<T>(ActionResult<T> result)
    {
        OkObjectResult response = result.Result
            .Should()
            .BeOfType<OkObjectResult>()
            .Which;

        return response.Value
            .Should()
            .BeOfType<T>()
            .Which;
    }

    private static void AssertBadRequest<T>(ActionResult<T> result, string message)
    {
        BadRequestObjectResult response = result.Result
            .Should()
            .BeOfType<BadRequestObjectResult>()
            .Which;

        response.Value
            .Should()
            .Be(message);
    }

    private sealed record OrderLine(long ItemId, int Quantity);
}
