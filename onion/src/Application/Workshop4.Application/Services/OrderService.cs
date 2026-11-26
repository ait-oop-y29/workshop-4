using System.Diagnostics;
using Workshop4.Application.Abstractions.Persistence;
using Workshop4.Application.Abstractions.Persistence.Models;
using Workshop4.Application.Abstractions.Persistence.Queries;
using Workshop4.Application.Contracts.Orders;
using Workshop4.Application.Contracts.Orders.Models;
using Workshop4.Application.Contracts.Orders.Operations;
using Workshop4.Application.Mapping;
using Workshop4.Application.Specifications;
using Workshop4.Domain.Items;
using Workshop4.Domain.Orders;
using Workshop4.Domain.Orders.Results;
using Workshop4.Domain.Shops;
using Workshop4.Domain.ValueObjects;

namespace Workshop4.Application.Services;

internal sealed class OrderService(
    IPersistenceContext context)
    : IOrderService
{
    public CreateOrder.Response Create(CreateOrder.Request request)
    {
        Shop? shop = context.Shops.FindById(request.ShopId);

        if (shop is null)
            return new CreateOrder.Response.Failure("Shop not found");

        var createModel = new OrderCreateModel(shop.Id.Value, OrderStateModel.Pending);

        Order order = context.Orders
            .Add(createModel)
            .MapToDomain();

        return new CreateOrder.Response.Success(order.MapToDto());
    }

    public AddOrderItem.Response AddItem(AddOrderItem.Request request)
    {
        Order? order = FindOrder(request.OrderId);

        if (order is null)
            return new AddOrderItem.Response.Failure("Order not found");

        Item? item = context.Items.FindById(request.ItemId);

        if (item is null)
            return new AddOrderItem.Response.Failure("Item not found");

        AddOrderItemResult orderItemResult = order.AddItem(item.Id, new Quantity(request.Quantity));

        if (orderItemResult is AddOrderItemResult.Failure failure)
            return new AddOrderItem.Response.Failure(failure.Message);

        if (orderItemResult is not AddOrderItemResult.Success { OrderItem: var orderItem })
            throw new UnreachableException("Unknown result");

        ItemCategory itemCategory = context.ItemCategories.GetById(item.CategoryId.Value);

        var createModel = new OrderItemCreateModel(
            orderItem.OrderId.Value,
            orderItem.ItemId.Value,
            orderItem.Quantity.Value);

        context.OrderItems.Add(createModel);

        var dto = new OrderItemDto(
            order.Id.Value,
            item.MapToDto(itemCategory),
            orderItem.Quantity.Value);

        return new AddOrderItem.Response.Success(dto);
    }

    public StartOrderProcessing.Response StartProcessing(StartOrderProcessing.Request request)
    {
        Order? order = FindOrder(request.OrderId);

        if (order is null)
            return new StartOrderProcessing.Response.Failure("Order not found");

        StartOrderProcessingResult result = order.StartProcessing();

        if (result is StartOrderProcessingResult.Failure failure)
            return new StartOrderProcessing.Response.Failure(failure.Message);

        if (result is not StartOrderProcessingResult.Success)
            throw new UnreachableException("Unknown result");

        context.Orders.Update(order.MapToModel());

        return new StartOrderProcessing.Response.Success(order.MapToDto());
    }

    public CompleteOrder.Response Complete(CompleteOrder.Request request)
    {
        Order? order = FindOrder(request.OrderId);

        if (order is null)
            return new CompleteOrder.Response.Failure("Order not found");

        CompleteOrderResult result = order.Complete();

        if (result is CompleteOrderResult.Failure failure)
            return new CompleteOrder.Response.Failure(failure.Message);

        if (result is not CompleteOrderResult.Success)
            throw new UnreachableException("Unknown result");

        context.Orders.Update(order.MapToModel());

        return new CompleteOrder.Response.Success(order.MapToDto());
    }

    public CancelOrder.Response Cancel(CancelOrder.Request request)
    {
        Order? order = FindOrder(request.OrderId);

        if (order is null)
            return new CancelOrder.Response.Failure("Order not found");

        CancelOrderResult result = order.Cancel();

        if (result is CancelOrderResult.Failure failure)
            return new CancelOrder.Response.Failure(failure.Message);

        if (result is not CancelOrderResult.Success)
            throw new UnreachableException("Unknown result");

        context.Orders.Update(order.MapToModel());

        return new CancelOrder.Response.Success(order.MapToDto());
    }

    public GetOrderDetails.Response GetDetails(GetOrderDetails.Request request)
    {
        Order? order = FindOrder(request.OrderId);

        if (order is null)
            return new GetOrderDetails.Response.Failure("Order not found");

        OrderItem[] orderItems = context.OrderItems
            .Query(OrderItemQuery.Build(builder => builder.WithOrderId(request.OrderId)))
            .Select(item => item.MapToDomain())
            .ToArray();

        var items = context.Items
            .Query(ItemQuery.Build(builder => builder.WithIds(orderItems.Select(x => x.ItemId.Value))))
            .Select(item => item.MapToDomain())
            .ToDictionary(item => item.Id);

        var itemCategories = context.ItemCategories
            .Query(ItemCategoryQuery.Build(builder => builder.WithIds(items.Values.Select(x => x.CategoryId.Value))))
            .Select(item => item.MapToDomain())
            .ToDictionary(itemCategory => itemCategory.Id);

        OrderItemDto[] orderItemDto = orderItems
            .Select(orderItem =>
            {
                Item item = items[orderItem.ItemId];
                ItemCategory itemCategory = itemCategories[item.CategoryId];

                return new OrderItemDto(
                    orderItem.OrderId.Value,
                    item.MapToDto(itemCategory),
                    orderItem.Quantity.Value);
            })
            .ToArray();

        var dto = new OrderDetailsDto(
            order.Id.Value,
            order.State.State.MapToDto(),
            orderItemDto,
            TotalCost: orderItems.Sum(orderItem => orderItem.Quantity.Value * items[orderItem.ItemId].Price.Value));

        return new GetOrderDetails.Response.Success(dto);
    }

    private Order? FindOrder(long orderId)
    {
        return context.Orders
            .Query(OrderQuery.Build(builder => builder.WithOrderId(orderId)))
            .Select(model => model.MapToDomain())
            .SingleOrDefault();
    }
}
