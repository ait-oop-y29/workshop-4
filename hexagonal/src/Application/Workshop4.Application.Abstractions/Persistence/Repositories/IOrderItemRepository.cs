using Workshop4.Application.Abstractions.Persistence.Models;
using Workshop4.Application.Abstractions.Persistence.Queries;

namespace Workshop4.Application.Abstractions.Persistence.Repositories;

public interface IOrderItemRepository
{
    void Add(OrderItemCreateModel orderItem);

    IEnumerable<OrderItemModel> Query(OrderItemQuery query);
}
