using Itmo.Dev.Platform.Persistence.Postgres.Plugins;
using Npgsql;
using Workshop4.Application.Abstractions.Persistence.Models;

namespace Workshop4.Infrastructure.Persistence.Plugins;

internal sealed class OrderStateDataSourcePlugin : IPostgresDataSourcePlugin
{
    public void Configure(NpgsqlDataSourceBuilder dataSource)
    {
        dataSource.MapEnum<OrderStateModel>("order_state");
    }
}
