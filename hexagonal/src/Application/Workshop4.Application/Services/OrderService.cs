using Workshop4.Application.Abstractions.Persistence;
using Workshop4.Application.Abstractions.Persistence.Models;
using Workshop4.Application.Abstractions.Persistence.Queries;
using Workshop4.Application.Contracts.Orders;
using Workshop4.Application.Contracts.Orders.Models;
using Workshop4.Application.Contracts.Orders.Operations;
using Workshop4.Application.Mapping;

namespace Workshop4.Application.Services;

internal sealed class OrderService(
    IPersistenceContext context)
    : IOrderService
{
    public CreateOrder.Response Create(CreateOrder.Request request)
    {
        ShopModel? shop = context.Shops
            .Query(ShopQuery.Build(builder => builder.WithId(request.ShopId)))
            .SingleOrDefault();

        if (shop is null)
            return new CreateOrder.Response.Failure("Shop not found");

        var createModel = new OrderCreateModel(shop.Id, OrderStateModel.Pending);
        OrderModel order = context.Orders.Add(createModel);

        return new CreateOrder.Response.Success(order.MapToDto());
    }

    public AddOrderItem.Response AddItem(AddOrderItem.Request request)
    {
        OrderModel? order = FindOrder(request.OrderId);

        if (order is null)
            return new AddOrderItem.Response.Failure("Order not found");

        ItemModel? item = context.Items
            .Query(ItemQuery.Build(builder => builder.WithId(request.ItemId)))
            .SingleOrDefault();

        if (item is null)
            return new AddOrderItem.Response.Failure("Item not found");

        ValidateQuantity(request.Quantity);

        if (order.State is not OrderStateModel.Pending)
            return new AddOrderItem.Response.Failure($"Cannot add item in {order.State} state");

        ItemCategoryModel itemCategory = context.ItemCategories
            .Query(ItemCategoryQuery.Build(builder => builder.WithId(item.CategoryId)))
            .Single();

        var dto = new OrderItemDto(
            order.Id,
            item.MapToDto(itemCategory),
            request.Quantity);

        var createModel = new OrderItemCreateModel(
            order.Id,
            item.Id,
            request.Quantity);

        context.OrderItems.Add(createModel);

        return new AddOrderItem.Response.Success(dto);
    }

    public StartOrderProcessing.Response StartProcessing(StartOrderProcessing.Request request)
    {
        OrderModel? order = FindOrder(request.OrderId);

        if (order is null)
            return new StartOrderProcessing.Response.Failure("Order not found");

        if (order.State is not OrderStateModel.Pending)
            return new StartOrderProcessing.Response.Failure($"Cannot start processing in {order.State} state");

        OrderModel updatedOrder = order with { State = OrderStateModel.Processing };
        context.Orders.Update(updatedOrder);

        return new StartOrderProcessing.Response.Success(updatedOrder.MapToDto());
    }

    public CompleteOrder.Response Complete(CompleteOrder.Request request)
    {
        OrderModel? order = FindOrder(request.OrderId);

        if (order is null)
            return new CompleteOrder.Response.Failure("Order not found");

        if (order.State is not OrderStateModel.Processing)
            return new CompleteOrder.Response.Failure($"Cannot complete in {order.State} state");

        OrderModel updatedOrder = order with { State = OrderStateModel.Completed };
        context.Orders.Update(updatedOrder);

        return new CompleteOrder.Response.Success(updatedOrder.MapToDto());
    }

    public CancelOrder.Response Cancel(CancelOrder.Request request)
    {
        OrderModel? order = FindOrder(request.OrderId);

        if (order is null)
            return new CancelOrder.Response.Failure("Order not found");

        if (order.State is not (OrderStateModel.Pending or OrderStateModel.Processing))
            return new CancelOrder.Response.Failure($"Cannot cancel in {order.State} state");

        OrderModel updatedOrder = order with { State = OrderStateModel.Cancelled };
        context.Orders.Update(updatedOrder);

        return new CancelOrder.Response.Success(updatedOrder.MapToDto());
    }

    public GetOrderDetails.Response GetDetails(GetOrderDetails.Request request)
    {
        OrderModel? order = FindOrder(request.OrderId);

        if (order is null)
            return new GetOrderDetails.Response.Failure("Order not found");

        OrderItemModel[] orderItems = context.OrderItems
            .Query(OrderItemQuery.Build(builder => builder.WithOrderId(request.OrderId)))
            .ToArray();

        foreach (OrderItemModel orderItem in orderItems)
        {
            ValidateQuantity(orderItem.Quantity);
        }

        var items = context.Items
            .Query(ItemQuery.Build(builder => builder.WithIds(orderItems.Select(item => item.ItemId))))
            .ToDictionary(item => item.Id);

        var itemCategories = context.ItemCategories
            .Query(ItemCategoryQuery.Build(builder => builder.WithIds(items.Values.Select(item => item.CategoryId))))
            .ToDictionary(category => category.Id);

        var itemDtos = new List<OrderItemDto>(orderItems.Length);
        decimal totalCost = 0;

        foreach (OrderItemModel orderItem in orderItems)
        {
            ItemModel item = items[orderItem.ItemId];
            ItemCategoryModel category = itemCategories[item.CategoryId];

            itemDtos.Add(new OrderItemDto(
                orderItem.OrderId,
                item.MapToDto(category),
                orderItem.Quantity));

            totalCost += orderItem.Quantity * item.Price;
        }

        var dto = new OrderDetailsDto(
            order.Id,
            order.State.MapToDto(),
            itemDtos,
            totalCost);

        return new GetOrderDetails.Response.Success(dto);
    }

    private OrderModel? FindOrder(long orderId)
    {
        return context.Orders
            .Query(OrderQuery.Build(builder => builder.WithOrderId(orderId)))
            .SingleOrDefault();
    }

    private static void ValidateQuantity(int quantity)
    {
        if (quantity <= 0)
            throw new ArgumentException("Quantity must be positive");
    }
}
