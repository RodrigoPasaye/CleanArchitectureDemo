using NorthWind.Sales.BusinessObjects.DTOs.CreateOrder;
using NorthWind.Sales.BusinessObjects.Interfaces.Controllers;
using NorthWind.Sales.BusinessObjects.Interfaces.Ports;
using NorthWind.Sales.BusinessObjects.Interfaces.Presenters;

namespace NorthWind.Sales.Controllers {
    public class CreateOrderController : ICreateOrderController {
        readonly ICreateOrderInputPort InputPort;
        readonly ICreateOrderPresenter Presenter;

        public CreateOrderController(ICreateOrderInputPort inputPort, ICreateOrderPresenter presenter) =>
            (InputPort, Presenter) = (inputPort, presenter);

        public async ValueTask<int> CreateOrder(CreateOrderDTO order) {
            await InputPort.Handle(order);
            return Presenter.OrderId;
        }
    }
}
