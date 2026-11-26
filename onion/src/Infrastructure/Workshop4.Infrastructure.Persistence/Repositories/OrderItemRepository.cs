using System.Data;
using Npgsql;
using Workshop4.Application.Abstractions.Persistence.Models;
using Workshop4.Application.Abstractions.Persistence.Queries;
using Workshop4.Application.Abstractions.Persistence.Repositories;

namespace Workshop4.Infrastructure.Persistence.Repositories;

internal sealed class OrderItemRepository(
    NpgsqlDataSource dataSource)
    : IOrderItemRepository
{
    public void Add(OrderItemCreateModel orderItem)
    {
        const string sql = """
        INSERT INTO order_items (order_id, item_id, quantity)
        VALUES (@order_id, @item_id, @quantity)
        """;

        using NpgsqlConnection connection = dataSource.OpenConnection();

        using NpgsqlCommand command = connection.CreateCommand();
        command.CommandText = sql;
        command.Parameters.Add(new NpgsqlParameter<long>("order_id", orderItem.OrderId));
        command.Parameters.Add(new NpgsqlParameter<long>("item_id", orderItem.ItemId));
        command.Parameters.Add(new NpgsqlParameter<int>("quantity", orderItem.Quantity));

        command.ExecuteNonQuery();
    }

    public IEnumerable<OrderItemModel> Query(OrderItemQuery query)
    {
        const string sql = """
        SELECT order_item_id, order_id, item_id, quantity
        FROM order_items
        WHERE cardinality(@order_ids) = 0 OR order_id = ANY(@order_ids)
        ORDER BY order_item_id
        """;

        using NpgsqlConnection connection = dataSource.OpenConnection();

        using NpgsqlCommand command = connection.CreateCommand();
        command.CommandText = sql;
        command.Parameters.Add(new NpgsqlParameter<long[]>("order_ids", query.OrderIds));

        using NpgsqlDataReader reader = command.ExecuteReader();

        while (reader.Read())
        {
            yield return ReadOrderItem(reader);
        }
    }

    private static OrderItemModel ReadOrderItem(NpgsqlDataReader reader)
    {
        return new OrderItemModel(
            reader.GetInt64("order_item_id"),
            reader.GetInt64("order_id"),
            reader.GetInt64("item_id"),
            reader.GetInt32("quantity"));
    }
}
