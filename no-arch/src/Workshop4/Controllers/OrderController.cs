using System.ComponentModel.DataAnnotations;
using System.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Npgsql;
using Workshop4.Dto;
using Workshop4.Models;

namespace Workshop4.Controllers;

[ApiController]
[Route("/api/order")]
public sealed class OrderController(
    NpgsqlDataSource dataSource)
    : ControllerBase
{
    [HttpPost]
    public ActionResult<OrderDto> Create([FromQuery, BindRequired, Range(1, long.MaxValue)] long shopId)
    {
        const string findShopSql = """
        SELECT shop_id
        FROM shops
        WHERE shop_id = @shop_id
        """;

        using NpgsqlConnection connection = dataSource.OpenConnection();

        using NpgsqlCommand findShopCommand = connection.CreateCommand();
        findShopCommand.CommandText = findShopSql;
        findShopCommand.Parameters.Add(new NpgsqlParameter<long>("shop_id", shopId));

        if (findShopCommand.ExecuteScalar() is null)
            return BadRequest("Shop not found");

        const string insertOrderSql = """
        INSERT INTO orders (shop_id, state)
        VALUES (@shop_id, @state)
        RETURNING order_id, shop_id, state
        """;

        using NpgsqlCommand insertOrderCommand = connection.CreateCommand();
        insertOrderCommand.CommandText = insertOrderSql;
        insertOrderCommand.Parameters.Add(new NpgsqlParameter<long>("shop_id", shopId));
        insertOrderCommand.Parameters.Add(new NpgsqlParameter<OrderStateModel>("state", OrderStateModel.Pending));

        using NpgsqlDataReader reader = insertOrderCommand.ExecuteReader();

        if (reader.Read() is false)
            throw new InvalidOperationException("Inserting an order returned no row.");

        OrderRow order = ReadOrder(reader);

        return Ok(new OrderDto(
            order.Id,
            order.ShopId,
            MapState(order.State)));
    }

    [HttpPost("{orderId:long}/item")]
    public ActionResult<OrderItemDto> AddItem(
        [FromRoute, Range(1, long.MaxValue)] long orderId,
        [FromBody] AddItemRequest httpRequest)
    {
        using NpgsqlConnection connection = dataSource.OpenConnection();
        OrderRow? order = FindOrder(connection, orderId);

        if (order is null)
            return BadRequest("Order not found");

        ItemDto? item = FindItem(connection, httpRequest.ItemId);

        if (item is null)
            return BadRequest("Item not found");

        ValidateQuantity(httpRequest.Quantity);

        if (order.State is not OrderStateModel.Pending)
            return BadRequest($"Cannot add item in {order.State} state");

        const string sql = """
        INSERT INTO order_items (order_id, item_id, quantity)
        VALUES (@order_id, @item_id, @quantity)
        """;

        using NpgsqlCommand command = connection.CreateCommand();
        command.CommandText = sql;
        command.Parameters.Add(new NpgsqlParameter<long>("order_id", order.Id));
        command.Parameters.Add(new NpgsqlParameter<long>("item_id", item.Id));
        command.Parameters.Add(new NpgsqlParameter<int>("quantity", httpRequest.Quantity));
        command.ExecuteNonQuery();

        return Ok(new OrderItemDto(
            order.Id,
            item,
            httpRequest.Quantity));
    }

    [HttpPost("{orderId:long}/start-processing")]
    public ActionResult<OrderDto> StartProcessing([FromRoute, Range(1, long.MaxValue)] long orderId)
    {
        using NpgsqlConnection connection = dataSource.OpenConnection();
        OrderRow? order = FindOrder(connection, orderId);

        if (order is null)
            return BadRequest("Order not found");

        if (order.State is not OrderStateModel.Pending)
            return BadRequest($"Cannot start processing in {order.State} state");

        return Ok(UpdateState(
            connection,
            order,
            OrderStateModel.Processing));
    }

    [HttpPost("{orderId:long}/complete")]
    public ActionResult<OrderDto> Complete([FromRoute, Range(1, long.MaxValue)] long orderId)
    {
        using NpgsqlConnection connection = dataSource.OpenConnection();
        OrderRow? order = FindOrder(connection, orderId);

        if (order is null)
            return BadRequest("Order not found");

        if (order.State is not OrderStateModel.Processing)
            return BadRequest($"Cannot complete in {order.State} state");

        return Ok(UpdateState(
            connection,
            order,
            OrderStateModel.Completed));
    }

    [HttpPost("{orderId:long}/cancel")]
    public ActionResult<OrderDto> Cancel([FromRoute, Range(1, long.MaxValue)] long orderId)
    {
        using NpgsqlConnection connection = dataSource.OpenConnection();
        OrderRow? order = FindOrder(connection, orderId);

        if (order is null)
            return BadRequest("Order not found");

        if (order.State is not (OrderStateModel.Pending or OrderStateModel.Processing))
            return BadRequest($"Cannot cancel in {order.State} state");

        return Ok(UpdateState(
            connection,
            order,
            OrderStateModel.Cancelled));
    }

    [HttpGet("{orderId:long}")]
    public ActionResult<OrderDetailsDto> GetDetails([FromRoute, Range(1, long.MaxValue)] long orderId)
    {
        using NpgsqlConnection connection = dataSource.OpenConnection();
        OrderRow? order = FindOrder(connection, orderId);

        if (order is null)
            return NotFound("Order not found");

        const string sql = """
        SELECT items.item_id, items.name AS item_name, items.price,
               item_categories.item_category_id, item_categories.name AS category_name, order_items.quantity
        FROM order_items
        INNER JOIN items ON items.item_id = order_items.item_id
        INNER JOIN item_categories ON item_categories.item_category_id = items.item_category_id
        WHERE order_items.order_id = @order_id
        ORDER BY order_items.order_item_id
        """;

        using NpgsqlCommand command = connection.CreateCommand();
        command.CommandText = sql;
        command.Parameters.Add(new NpgsqlParameter<long>("order_id", order.Id));

        using NpgsqlDataReader reader = command.ExecuteReader();
        var items = new List<OrderItemDto>();
        decimal totalCost = 0;

        while (reader.Read())
        {
            int quantity = reader.GetInt32("quantity");
            ValidateQuantity(quantity);

            ItemDto item = ReadItem(reader);

            items.Add(new OrderItemDto(
                order.Id,
                item,
                quantity));

            totalCost += quantity * item.Price;
        }

        return Ok(new OrderDetailsDto(
            order.Id,
            MapState(order.State),
            items,
            totalCost));
    }

    private static OrderRow? FindOrder(NpgsqlConnection connection, long orderId)
    {
        const string sql = """
        SELECT order_id, shop_id, state
        FROM orders
        WHERE order_id = @order_id
        """;

        using NpgsqlCommand command = connection.CreateCommand();
        command.CommandText = sql;
        command.Parameters.Add(new NpgsqlParameter<long>("order_id", orderId));

        using NpgsqlDataReader reader = command.ExecuteReader();

        return reader.Read() ? ReadOrder(reader) : null;
    }

    private static ItemDto? FindItem(NpgsqlConnection connection, long itemId)
    {
        const string sql = """
        SELECT items.item_id, items.name AS item_name, items.price,
               item_categories.item_category_id, item_categories.name AS category_name
        FROM items
        INNER JOIN item_categories ON item_categories.item_category_id = items.item_category_id
        WHERE items.item_id = @item_id
        """;

        using NpgsqlCommand command = connection.CreateCommand();
        command.CommandText = sql;
        command.Parameters.Add(new NpgsqlParameter<long>("item_id", itemId));

        using NpgsqlDataReader reader = command.ExecuteReader();

        return reader.Read() ? ReadItem(reader) : null;
    }

    private static OrderDto UpdateState(NpgsqlConnection connection, OrderRow order, OrderStateModel state)
    {
        const string sql = """
        UPDATE orders
        SET shop_id = @shop_id, state = @state
        WHERE order_id = @order_id
        """;

        using NpgsqlCommand command = connection.CreateCommand();
        command.CommandText = sql;
        command.Parameters.Add(new NpgsqlParameter<long>("order_id", order.Id));
        command.Parameters.Add(new NpgsqlParameter<long>("shop_id", order.ShopId));
        command.Parameters.Add(new NpgsqlParameter<OrderStateModel>("state", state));
        command.ExecuteNonQuery();

        return new OrderDto(
            order.Id,
            order.ShopId,
            MapState(state));
    }

    private static OrderRow ReadOrder(NpgsqlDataReader reader)
    {
        return new OrderRow(
            reader.GetInt64("order_id"),
            reader.GetInt64("shop_id"),
            reader.GetFieldValue<OrderStateModel>("state"));
    }

    private static ItemDto ReadItem(NpgsqlDataReader reader)
    {
        var category = new ItemCategoryDto(reader.GetInt64("item_category_id"), reader.GetString("category_name"));

        return new ItemDto(
            reader.GetInt64("item_id"),
            reader.GetString("item_name"),
            category,
            reader.GetDecimal("price"));
    }

    private static OrderStateDto MapState(OrderStateModel state) => state switch
    {
        OrderStateModel.Pending => OrderStateDto.Pending,
        OrderStateModel.Processing => OrderStateDto.Processing,
        OrderStateModel.Completed => OrderStateDto.Complted,
        OrderStateModel.Cancelled => OrderStateDto.Cancelled,
        _ => throw new InvalidOperationException($"Unknown persisted order state '{state}'."),
    };

    private static void ValidateQuantity(int quantity)
    {
        if (quantity <= 0)
            throw new ArgumentException("Quantity must be positive");
    }
}
