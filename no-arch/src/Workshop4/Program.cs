using Itmo.Dev.Platform.Common.Extensions;
using Itmo.Dev.Platform.Persistence.Abstractions.Extensions;
using Itmo.Dev.Platform.Persistence.Postgres.Extensions;
using Itmo.Dev.Platform.Persistence.Postgres.Plugins;
using Npgsql;
using Workshop4;
using Workshop4.Migrations;
using Workshop4.Models;

WebApplicationBuilder builder = WebApplication.CreateBuilder(args);

builder.Services.AddPlatform(platform => platform.WithSystemTextJsonConfiguration());

builder.Services.AddPlatformPersistence(persistence => persistence.UsePostgres(postgres => postgres
    .WithConnectionOptions("Infrastructure:Persistence:Postgres")
    .WithMigrationsFrom(typeof(Init).Assembly)
    .WithDataSourcePlugin<OrderStateDataSourcePlugin>()));

builder.Services.AddControllers();
builder.Services.AddSwaggerGen().AddEndpointsApiExplorer();

WebApplication app = builder.Build();

app.UseSwagger();
app.UseSwaggerUI();

app.MapControllers();

app.Run();

namespace Workshop4
{
    internal sealed class OrderStateDataSourcePlugin : IPostgresDataSourcePlugin
    {
        public void Configure(NpgsqlDataSourceBuilder dataSource)
        {
            dataSource.MapEnum<OrderStateModel>("order_state");
        }
    }
}
