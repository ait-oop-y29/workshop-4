using System.Data;
using Npgsql;
using Workshop4.Application.Abstractions.Persistence.Models;
using Workshop4.Application.Abstractions.Persistence.Queries;
using Workshop4.Application.Abstractions.Persistence.Repositories;

namespace Workshop4.Infrastructure.Persistence.Repositories;

internal sealed class ItemCategoryRepository(
    NpgsqlDataSource dataSource)
    : IItemCategoryRepository
{
    public ItemCategoryModel Add(ItemCategoryCreateModel itemCategory)
    {
        const string sql = """
        INSERT INTO item_categories (name)
        VALUES (@name)
        RETURNING item_category_id, name
        """;

        using NpgsqlConnection connection = dataSource.OpenConnection();

        using NpgsqlCommand command = connection.CreateCommand();
        command.CommandText = sql;
        command.Parameters.Add(new NpgsqlParameter<string>("name", itemCategory.Name));

        using NpgsqlDataReader reader = command.ExecuteReader();

        return reader.Read()
            ? ReadItemCategory(reader)
            : throw new InvalidOperationException("The insert did not return an item category.");
    }

    public IEnumerable<ItemCategoryModel> Query(ItemCategoryQuery query)
    {
        const string sql = """
            SELECT item_category_id, name
            FROM item_categories
            WHERE cardinality(@ids) = 0 OR item_category_id = ANY(@ids)
            """;

        using NpgsqlConnection connection = dataSource.OpenConnection();

        using NpgsqlCommand command = connection.CreateCommand();
        command.CommandText = sql;
        command.Parameters.Add(new NpgsqlParameter<long[]>("ids", query.Ids));

        using NpgsqlDataReader reader = command.ExecuteReader();

        while (reader.Read())
        {
            yield return ReadItemCategory(reader);
        }
    }

    private static ItemCategoryModel ReadItemCategory(NpgsqlDataReader reader)
    {
        return new ItemCategoryModel(
            reader.GetInt64("item_category_id"),
            reader.GetString("name"));
    }
}
