using System;
using System.Collections.Generic;
using System.Text;

namespace Module8
{
    public class PaymentService
    {
        private readonly IOrderMediator _mediator;
        public PaymentService(IOrderMediator mediator) => _mediator = mediator;
        public void AuthorizePayment() => Console.WriteLine("Authorizing payment...");
    }
}
