using System;
using System.Collections.Generic;
using System.Text;

namespace Module8
{
    public class ProcessingState : IOrderState
    {
        public void Canceled(OrderContext context)
        {
            Console.WriteLine("Order canceled.");
            context.SetState(new CanceledState());
        }

        public void Pending(OrderContext context) => Console.WriteLine("Order already processing.");

        public void Processing(OrderContext context) => Console.WriteLine("Order processing.");

        public void Shipped(OrderContext context) 
        { 
            Console.WriteLine("Order shipped.");
            context.SetState(new ShippedState());
        }
    }
}
