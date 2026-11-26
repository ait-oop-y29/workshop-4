using Workshop4.Infrastructure.Persistence.Models;
using Workshop4.Infrastructure.Persistence.Queries;

namespace Workshop4.Infrastructure.Persistence.Repositories;

public interface IOrderRepository
{
    OrderModel Add(OrderCreateModel order);

    void Update(OrderModel order);

    IEnumerable<OrderModel> Query(OrderQuery query);
}
