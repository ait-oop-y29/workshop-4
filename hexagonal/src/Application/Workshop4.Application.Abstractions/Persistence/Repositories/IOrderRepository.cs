using Workshop4.Application.Abstractions.Persistence.Models;
using Workshop4.Application.Abstractions.Persistence.Queries;

namespace Workshop4.Application.Abstractions.Persistence.Repositories;

public interface IOrderRepository
{
    OrderModel Add(OrderCreateModel order);

    void Update(OrderModel order);

    IEnumerable<OrderModel> Query(OrderQuery query);
}
