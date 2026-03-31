using System;
using System.Collections.Generic;
using System.Text;

namespace Module8
{
    public class PendingState : IOrderState
    {
        public void Canceled(OrderContext context)
        {
            Console.WriteLine("Order canceled.");
            context.SetState(new CanceledState());
        }

        public void Pending(OrderContext context) => Console.WriteLine("Order pending.");

        public void Processing(OrderContext context) 
        { 
            Console.WriteLine("Order processing.");
            context.SetState(new ProcessingState());
        }

        public void Shipped(OrderContext context) => Console.WriteLine("Order must be processed before it can be shipped.");
    }
}
