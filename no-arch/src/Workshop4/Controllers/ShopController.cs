using System.ComponentModel.DataAnnotations;
using System.Data;
using Microsoft.AspNetCore.Mvc;
using Npgsql;
using Workshop4.Dto;
using Workshop4.Models;

namespace Workshop4.Controllers;

[ApiController]
[Route("/api/shop")]
public sealed class ShopController(
    NpgsqlDataSource dataSource)
    : ControllerBase
{
    [HttpPost]
    public ActionResult<ShopDto> CreateShop([FromQuery] string name)
    {
        using NpgsqlConnection connection = dataSource.OpenConnection();
        using NpgsqlCommand command = connection.CreateCommand();
        command.CommandText = """
            INSERT INTO shops (name)
            VALUES (@name)
            RETURNING shop_id, name
            """;

        command.Parameters.Add(new NpgsqlParameter<string>("name", name));

        using NpgsqlDataReader reader = command.ExecuteReader();

        if (reader.Read() is false)
            throw new InvalidOperationException("Inserting a shop returned no row.");

        var shop = new ShopDto(reader.GetInt64("shop_id"), reader.GetString("name"));

        return Ok(shop);
    }

    [HttpPost("{shopId:long}/item")]
    public ActionResult<ShopItemDto> AddItem(
        [FromRoute, Range(1, long.MaxValue)] long shopId,
        [FromBody] AddItemRequest httpRequest)
    {
        using NpgsqlConnection connection = dataSource.OpenConnection();
        using NpgsqlCommand shopCommand = connection.CreateCommand();
        shopCommand.CommandText = """
            SELECT name
            FROM shops
            WHERE shop_id = @shop_id
            """;

        shopCommand.Parameters.Add(new NpgsqlParameter<long>("shop_id", shopId));

        if (shopCommand.ExecuteScalar() is not string shopName)
            return BadRequest("Shop not found");

        ItemDto? item = FindItem(connection, httpRequest.ItemId);

        if (item is null)
            return BadRequest("Item not found");

        if (httpRequest.Quantity <= 0)
            throw new ArgumentException("Quantity must be positive");

        using NpgsqlCommand upsertCommand = connection.CreateCommand();
        upsertCommand.CommandText = """
            INSERT INTO shop_items (shop_id, item_id, quantity)
            VALUES (@shop_id, @item_id, @quantity)
            ON CONFLICT (shop_id, item_id) DO UPDATE
            SET quantity = shop_items.quantity + EXCLUDED.quantity
            """;

        upsertCommand.Parameters.Add(new NpgsqlParameter<long>("shop_id", shopId));
        upsertCommand.Parameters.Add(new NpgsqlParameter<long>("item_id", httpRequest.ItemId));
        upsertCommand.Parameters.Add(new NpgsqlParameter<int>("quantity", httpRequest.Quantity));
        upsertCommand.ExecuteNonQuery();

        var shop = new ShopDto(shopId, shopName);

        return Ok(new ShopItemDto(
            shop,
            item,
            httpRequest.Quantity));
    }

    private static ItemDto? FindItem(NpgsqlConnection connection, long itemId)
    {
        using NpgsqlCommand command = connection.CreateCommand();
        command.CommandText = """
            SELECT items.item_id, items.name, items.price,
                   item_categories.item_category_id, item_categories.name AS category_name
            FROM items
            JOIN item_categories ON item_categories.item_category_id = items.item_category_id
            WHERE items.item_id = @item_id
            """;

        command.Parameters.Add(new NpgsqlParameter<long>("item_id", itemId));

        using NpgsqlDataReader reader = command.ExecuteReader();

        if (reader.Read() is false)
            return null;

        var category = new ItemCategoryDto(reader.GetInt64("item_category_id"), reader.GetString("category_name"));

        return new ItemDto(
            reader.GetInt64("item_id"),
            reader.GetString("name"),
            category,
            reader.GetDecimal("price"));
    }
}
