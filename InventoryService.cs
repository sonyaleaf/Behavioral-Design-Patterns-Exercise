using System;
using System.Collections.Generic;
using System.Text;

namespace Module8
{
    public class InventoryService
    {
        private readonly IOrderMediator _mediator;
        public InventoryService(IOrderMediator mediator) => _mediator = mediator;
        public void CheckInventory() => Console.WriteLine("Checking inventory...");
    }
}
