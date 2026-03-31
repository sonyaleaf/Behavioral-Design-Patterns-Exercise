using System;
using System.Collections.Generic;
using System.Text;

namespace Module8
{
    public class OrderService
    {
        private readonly IOrderMediator _mediator;
        public OrderService(IOrderMediator mediator) => _mediator = mediator;
        public void PlaceOrder() => _mediator.Notify(this, "PlaceOrder");
    }
}
