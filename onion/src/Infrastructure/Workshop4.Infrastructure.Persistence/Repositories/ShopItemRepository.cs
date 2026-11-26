using System.Data;
using Npgsql;
using Workshop4.Application.Abstractions.Persistence.Models;
using Workshop4.Application.Abstractions.Persistence.Queries;
using Workshop4.Application.Abstractions.Persistence.Repositories;

namespace Workshop4.Infrastructure.Persistence.Repositories;

internal sealed class ShopItemRepository(
    NpgsqlDataSource dataSource)
    : IShopItemRepository
{
    public void Add(ShopItemModel shopItem)
    {
        const string sql = """
        INSERT INTO shop_items (shop_id, item_id, quantity)
        VALUES (@shop_id, @item_id, @quantity)
        ON CONFLICT (shop_id, item_id) DO UPDATE
        SET quantity = shop_items.quantity + EXCLUDED.quantity
        """;

        using NpgsqlConnection connection = dataSource.OpenConnection();

        using NpgsqlCommand command = connection.CreateCommand();
        command.CommandText = sql;
        command.Parameters.Add(new NpgsqlParameter<long>("shop_id", shopItem.ShopId));
        command.Parameters.Add(new NpgsqlParameter<long>("item_id", shopItem.ItemId));
        command.Parameters.Add(new NpgsqlParameter<int>("quantity", shopItem.Quantity));

        command.ExecuteNonQuery();
    }

    public IEnumerable<ShopItemModel> Query(ShopItemQuery query)
    {
        const string sql = """
        SELECT shop_id, item_id, quantity
        FROM shop_items
        WHERE (cardinality(@shop_ids) = 0 OR shop_id = ANY(@shop_ids))
            AND (cardinality(@item_ids) = 0 OR item_id = ANY(@item_ids))
        """;

        using NpgsqlConnection connection = dataSource.OpenConnection();

        using NpgsqlCommand command = connection.CreateCommand();
        command.CommandText = sql;
        command.Parameters.Add(new NpgsqlParameter<long[]>("shop_ids", query.ShopIds));
        command.Parameters.Add(new NpgsqlParameter<long[]>("item_ids", query.ItemIds));

        using NpgsqlDataReader reader = command.ExecuteReader();

        while (reader.Read())
        {
            yield return new ShopItemModel(
                reader.GetInt64("shop_id"),
                reader.GetInt64("item_id"),
                reader.GetInt32("quantity"));
        }
    }
}
