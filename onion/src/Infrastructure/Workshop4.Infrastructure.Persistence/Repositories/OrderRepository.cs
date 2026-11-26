using System.Data;
using Npgsql;
using Workshop4.Application.Abstractions.Persistence.Models;
using Workshop4.Application.Abstractions.Persistence.Queries;
using Workshop4.Application.Abstractions.Persistence.Repositories;

namespace Workshop4.Infrastructure.Persistence.Repositories;

internal sealed class OrderRepository(
    NpgsqlDataSource dataSource)
    : IOrderRepository
{
    public OrderModel Add(OrderCreateModel order)
    {
        const string sql = """
        INSERT INTO orders (shop_id, state)
        VALUES (@shop_id, @state)
        RETURNING order_id, shop_id, state
        """;

        using NpgsqlConnection connection = dataSource.OpenConnection();

        using NpgsqlCommand command = connection.CreateCommand();
        command.CommandText = sql;
        command.Parameters.Add(new NpgsqlParameter<long>("shop_id", order.ShopId));
        command.Parameters.Add(new NpgsqlParameter<OrderStateModel>("state", order.State));

        using NpgsqlDataReader reader = command.ExecuteReader();

        return reader.Read()
            ? ReadOrder(reader)
            : throw new InvalidOperationException("Inserting an order returned no row.");
    }

    public void Update(OrderModel order)
    {
        const string sql = """
        UPDATE orders
        SET shop_id = @shop_id, state = @state
        WHERE order_id = @order_id
        """;

        using NpgsqlConnection connection = dataSource.OpenConnection();

        using NpgsqlCommand command = connection.CreateCommand();
        command.CommandText = sql;
        command.Parameters.Add(new NpgsqlParameter<long>("order_id", order.Id));
        command.Parameters.Add(new NpgsqlParameter<long>("shop_id", order.ShopId));
        command.Parameters.Add(new NpgsqlParameter<OrderStateModel>("state", order.State));

        command.ExecuteNonQuery();
    }

    public IEnumerable<OrderModel> Query(OrderQuery query)
    {
        const string sql = """
        SELECT order_id, shop_id, state
        FROM orders
        WHERE cardinality(@order_ids) = 0 OR order_id = ANY(@order_ids)
        """;

        using NpgsqlConnection connection = dataSource.OpenConnection();

        using NpgsqlCommand command = connection.CreateCommand();
        command.CommandText = sql;
        command.Parameters.Add(new NpgsqlParameter<long[]>("order_ids", query.OrderIds));

        using NpgsqlDataReader reader = command.ExecuteReader();

        while (reader.Read())
        {
            yield return ReadOrder(reader);
        }
    }

    private static OrderModel ReadOrder(NpgsqlDataReader reader)
    {
        return new OrderModel(
            reader.GetInt64("order_id"),
            reader.GetInt64("shop_id"),
            reader.GetFieldValue<OrderStateModel>("state"));
    }
}
