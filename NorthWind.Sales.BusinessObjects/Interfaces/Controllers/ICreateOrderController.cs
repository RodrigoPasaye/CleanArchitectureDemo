using NorthWind.Sales.BusinessObjects.DTOs.CreateOrder;

namespace NorthWind.Sales.BusinessObjects.Interfaces.Controllers {
    public interface ICreateOrderController {
        ValueTask<int> CreateOrder(CreateOrderDTO order);
    }
}
