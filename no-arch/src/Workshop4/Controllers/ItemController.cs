using System.Data;
using Microsoft.AspNetCore.Mvc;
using Npgsql;
using Workshop4.Dto;
using Workshop4.Models;

namespace Workshop4.Controllers;

[ApiController]
[Route("/api/item")]
public sealed class ItemController(
    NpgsqlDataSource dataSource)
    : ControllerBase
{
    [HttpPost("category")]
    public ActionResult<ItemCategoryDto> CreateItemCategory(string name)
    {
        using NpgsqlConnection connection = dataSource.OpenConnection();
        using NpgsqlCommand command = connection.CreateCommand();
        command.CommandText = """
            INSERT INTO item_categories (name)
            VALUES (@name)
            RETURNING item_category_id, name
            """;

        command.Parameters.Add(new NpgsqlParameter<string>("name", name));

        using NpgsqlDataReader reader = command.ExecuteReader();

        if (reader.Read() is false)
            throw new InvalidOperationException("The insert did not return an item category.");

        var category = new ItemCategoryDto(reader.GetInt64("item_category_id"), reader.GetString("name"));

        return Ok(category);
    }

    [HttpPost]
    public ActionResult<ItemDto> CreateItem([FromBody] CreateItemRequest httpRequest)
    {
        using NpgsqlConnection connection = dataSource.OpenConnection();
        using NpgsqlCommand categoryCommand = connection.CreateCommand();
        categoryCommand.CommandText = """
            SELECT name
            FROM item_categories
            WHERE item_category_id = @category_id
            """;

        categoryCommand.Parameters.Add(new NpgsqlParameter<long>("category_id", httpRequest.CategoryId));

        if (categoryCommand.ExecuteScalar() is not string categoryName)
            return BadRequest("Category not found");

        if (httpRequest.Price <= 0)
            throw new ArgumentException("Price must be positive");

        using NpgsqlCommand insertCommand = connection.CreateCommand();
        insertCommand.CommandText = """
            INSERT INTO items (name, item_category_id, price)
            VALUES (@name, @category_id, @price)
            RETURNING item_id, name, price
            """;

        insertCommand.Parameters.Add(new NpgsqlParameter<string>("name", httpRequest.Name));
        insertCommand.Parameters.Add(new NpgsqlParameter<long>("category_id", httpRequest.CategoryId));
        insertCommand.Parameters.Add(new NpgsqlParameter<decimal>("price", httpRequest.Price));

        using NpgsqlDataReader reader = insertCommand.ExecuteReader();

        if (reader.Read() is false)
            throw new InvalidOperationException("The insert did not return an item.");

        var category = new ItemCategoryDto(httpRequest.CategoryId, categoryName);

        var item = new ItemDto(
            reader.GetInt64("item_id"),
            reader.GetString("name"),
            category,
            reader.GetDecimal("price"));

        return Ok(item);
    }
}
