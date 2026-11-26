using FluentMigrator;
using Itmo.Dev.Platform.Persistence.Postgres.Migrations;

namespace Workshop4.Infrastructure.Persistence.Migrations;

[Migration(1795712887, "Init")]
public sealed class Init : SqlMigration
{
    protected override string GetUpSql(IServiceProvider serviceProvider) =>
        """
        create table item_categories
        (
            item_category_id bigint generated always as identity primary key,
            name text not null
        );

        create table items
        (
            item_id bigint generated always as identity primary key,
            name text not null,
            item_category_id bigint not null references item_categories (item_category_id),
            price numeric not null
        );

        create table shops
        (
            shop_id bigint generated always as identity primary key,
            name text not null
        );

        create table shop_items
        (
            shop_id bigint not null references shops (shop_id),
            item_id bigint not null references items (item_id),
            quantity integer not null,
            primary key (shop_id, item_id)
        );

        create type order_state as enum ('pending', 'processing', 'completed', 'cancelled');

        create table orders
        (
            order_id bigint generated always as identity primary key,
            shop_id bigint not null references shops (shop_id),
            state order_state not null
        );

        create table order_items
        (
            order_item_id bigint generated always as identity primary key,
            order_id bigint not null references orders (order_id),
            item_id bigint not null references items (item_id),
            quantity integer not null
        );
        """;

    protected override string GetDownSql(IServiceProvider serviceProvider) =>
        """
        drop table order_items;
        drop table orders;
        drop type order_state;
        drop table shop_items;
        drop table shops;
        drop table items;
        drop table item_categories;
        """;
}
