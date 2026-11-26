using System.Data;
using Npgsql;
using Workshop4.Application.Abstractions.Persistence.Models;
using Workshop4.Application.Abstractions.Persistence.Queries;
using Workshop4.Application.Abstractions.Persistence.Repositories;

namespace Workshop4.Infrastructure.Persistence.Repositories;

internal sealed class ShopRepository(
    NpgsqlDataSource dataSource)
    : IShopRepository
{
    public ShopModel Add(ShopCreateModel shop)
    {
        const string sql = """
        INSERT INTO shops (name)
        VALUES (@name)
        RETURNING shop_id, name
        """;

        using NpgsqlConnection connection = dataSource.OpenConnection();

        using NpgsqlCommand command = connection.CreateCommand();
        command.CommandText = sql;
        command.Parameters.Add(new NpgsqlParameter<string>("name", shop.Name));

        using NpgsqlDataReader reader = command.ExecuteReader();

        return reader.Read()
            ? ReadShop(reader)
            : throw new InvalidOperationException("Inserting a shop returned no row.");
    }

    public IEnumerable<ShopModel> Query(ShopQuery query)
    {
        const string sql = """
        SELECT shop_id, name
        FROM shops
        WHERE cardinality(@ids) = 0 OR shop_id = ANY(@ids)
        """;

        using NpgsqlConnection connection = dataSource.OpenConnection();

        using NpgsqlCommand command = connection.CreateCommand();
        command.CommandText = sql;
        command.Parameters.Add(new NpgsqlParameter<long[]>("ids", query.Ids));

        using NpgsqlDataReader reader = command.ExecuteReader();

        while (reader.Read())
        {
            yield return ReadShop(reader);
        }
    }

    private static ShopModel ReadShop(NpgsqlDataReader reader)
    {
        return new ShopModel(
            reader.GetInt64("shop_id"),
            reader.GetString("name"));
    }
}
