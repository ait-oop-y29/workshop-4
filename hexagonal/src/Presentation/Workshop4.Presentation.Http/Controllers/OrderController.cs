using System.ComponentModel.DataAnnotations;
using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Workshop4.Application.Contracts.Orders;
using Workshop4.Application.Contracts.Orders.Models;
using Workshop4.Application.Contracts.Orders.Operations;
using Workshop4.Presentation.Http.Models;

namespace Workshop4.Presentation.Http.Controllers;

[ApiController]
[Route("/api/order")]
public sealed class OrderController(
    IOrderService orderService)
    : ControllerBase
{
    [HttpPost]
    public ActionResult<OrderDto> Create([FromQuery, BindRequired, Range(1, long.MaxValue)] long shopId)
    {
        var request = new CreateOrder.Request(shopId);
        CreateOrder.Response response = orderService.Create(request);

        return response switch
        {
            CreateOrder.Response.Success success => Ok(success.Order),
            CreateOrder.Response.Failure failure => BadRequest(failure.Message),
            _ => throw new UnreachableException(),
        };
    }

    [HttpPost("{orderId:long}/item")]
    public ActionResult<OrderItemDto> AddItem(
        [FromRoute, Range(1, long.MaxValue)] long orderId,
        [FromBody] AddItemRequest httpRequest)
    {
        var request = new AddOrderItem.Request(
            orderId,
            httpRequest.ItemId,
            httpRequest.Quantity);

        AddOrderItem.Response response = orderService.AddItem(request);

        return response switch
        {
            AddOrderItem.Response.Success success => Ok(success.OrderItem),
            AddOrderItem.Response.Failure failure => BadRequest(failure.Message),
            _ => throw new UnreachableException(),
        };
    }

    [HttpPost("{orderId:long}/start-processing")]
    public ActionResult<OrderDto> StartProcessing([FromRoute, Range(1, long.MaxValue)] long orderId)
    {
        var request = new StartOrderProcessing.Request(orderId);
        StartOrderProcessing.Response response = orderService.StartProcessing(request);

        return response switch
        {
            StartOrderProcessing.Response.Success success => Ok(success.Order),
            StartOrderProcessing.Response.Failure failure => BadRequest(failure.Message),
            _ => throw new UnreachableException(),
        };
    }

    [HttpPost("{orderId:long}/complete")]
    public ActionResult<OrderDto> Complete([FromRoute, Range(1, long.MaxValue)] long orderId)
    {
        var request = new CompleteOrder.Request(orderId);
        CompleteOrder.Response response = orderService.Complete(request);

        return response switch
        {
            CompleteOrder.Response.Success success => Ok(success.Order),
            CompleteOrder.Response.Failure failure => BadRequest(failure.Message),
            _ => throw new UnreachableException(),
        };
    }

    [HttpPost("{orderId:long}/cancel")]
    public ActionResult<OrderDto> Cancel([FromRoute, Range(1, long.MaxValue)] long orderId)
    {
        var request = new CancelOrder.Request(orderId);
        CancelOrder.Response response = orderService.Cancel(request);

        return response switch
        {
            CancelOrder.Response.Success success => Ok(success.Order),
            CancelOrder.Response.Failure failure => BadRequest(failure.Message),
            _ => throw new UnreachableException(),
        };
    }

    [HttpGet("{orderId:long}")]
    public ActionResult<OrderDetailsDto> GetDetails([FromRoute, Range(1, long.MaxValue)] long orderId)
    {
        var request = new GetOrderDetails.Request(orderId);
        GetOrderDetails.Response response = orderService.GetDetails(request);

        return response switch
        {
            GetOrderDetails.Response.Success success => Ok(success.Order),
            GetOrderDetails.Response.Failure failure => NotFound(failure.Message),
            _ => throw new UnreachableException(),
        };
    }
}
