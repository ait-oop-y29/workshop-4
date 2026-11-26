using Workshop4.Infrastructure.Persistence.Models;
using Workshop4.Infrastructure.Persistence.Queries;

namespace Workshop4.Infrastructure.Persistence.Repositories;

public interface IOrderItemRepository
{
    void Add(OrderItemCreateModel orderItem);

    IEnumerable<OrderItemModel> Query(OrderItemQuery query);
}
