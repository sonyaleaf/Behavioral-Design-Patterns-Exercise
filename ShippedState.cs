using System;
using System.Collections.Generic;
using System.Text;

namespace Module8
{
    public class ShippedState : IOrderState
    {
        public void Canceled(OrderContext context) => Console.WriteLine("Order was already shipped and cannot be canceled.");

        public void Pending(OrderContext context) => Console.WriteLine("Order was already shipped.");

        public void Processing(OrderContext context) => Console.WriteLine("Order was already shipped.");

        public void Shipped(OrderContext context) => Console.WriteLine("Order shipped.");
    }
}
