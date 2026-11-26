using Workshop4.Application.Contracts.Orders.Operations;

namespace Workshop4.Application.Contracts.Orders;

public interface IOrderService
{
    CreateOrder.Response Create(CreateOrder.Request request);

    AddOrderItem.Response AddItem(AddOrderItem.Request request);

    StartOrderProcessing.Response StartProcessing(StartOrderProcessing.Request request);

    CompleteOrder.Response Complete(CompleteOrder.Request request);

    CancelOrder.Response Cancel(CancelOrder.Request request);

    GetOrderDetails.Response GetDetails(GetOrderDetails.Request request);
}
