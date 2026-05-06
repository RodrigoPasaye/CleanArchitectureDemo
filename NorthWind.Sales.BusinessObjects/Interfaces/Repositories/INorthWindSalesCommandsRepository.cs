using NorthWind.Entities.Interfaces;
using NorthWind.Sales.BusinessObjects.Aggregates;

namespace NorthWind.Sales.BusinessObjects.Interfaces.Repositories {
    public interface INorthWindSalesCommandsRepository : IUnitOfWork {
        ValueTask CreateOrder(OrderAggregate order);
    }
}
