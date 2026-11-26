using System.Data;
using Npgsql;
using Workshop4.Application.Abstractions.Persistence.Models;
using Workshop4.Application.Abstractions.Persistence.Queries;
using Workshop4.Application.Abstractions.Persistence.Repositories;

namespace Workshop4.Infrastructure.Persistence.Repositories;

internal sealed class ItemRepository(
    NpgsqlDataSource dataSource)
    : IItemRepository
{
    public ItemModel Add(ItemCreateModel item)
    {
        const string sql = """
        INSERT INTO items (name, item_category_id, price)
        VALUES (@name, @category_id, @price)
        RETURNING item_id, name, item_category_id, price
        """;

        using NpgsqlConnection connection = dataSource.OpenConnection();

        using NpgsqlCommand command = connection.CreateCommand();
        command.CommandText = sql;
        command.Parameters.Add(new NpgsqlParameter<string>("name", item.Name));
        command.Parameters.Add(new NpgsqlParameter<long>("category_id", item.CategoryId));
        command.Parameters.Add(new NpgsqlParameter<decimal>("price", item.Price));

        using NpgsqlDataReader reader = command.ExecuteReader();

        return reader.Read()
            ? ReadItem(reader)
            : throw new InvalidOperationException("The insert did not return an item.");
    }

    public IEnumerable<ItemModel> Query(ItemQuery query)
    {
        const string sql = """
        SELECT item_id, name, item_category_id, price
        FROM items
        WHERE (cardinality(@ids) = 0 OR item_id = ANY(@ids))
            AND (cardinality(@category_ids) = 0 OR item_category_id = ANY(@category_ids))
        """;

        using NpgsqlConnection connection = dataSource.OpenConnection();

        using NpgsqlCommand command = connection.CreateCommand();
        command.CommandText = sql;
        command.Parameters.Add(new NpgsqlParameter<long[]>("ids", query.Ids));
        command.Parameters.Add(new NpgsqlParameter<long[]>("category_ids", query.CategoryIds));

        using NpgsqlDataReader reader = command.ExecuteReader();

        while (reader.Read())
        {
            yield return ReadItem(reader);
        }
    }

    private static ItemModel ReadItem(NpgsqlDataReader reader)
    {
        return new ItemModel(
            reader.GetInt64("item_id"),
            reader.GetString("name"),
            reader.GetInt64("item_category_id"),
            reader.GetDecimal("price"));
    }
}
