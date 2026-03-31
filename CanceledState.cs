using System;
using System.Collections.Generic;
using System.Text;

namespace Module8
{
    public class CanceledState : IOrderState
    {
        public void Canceled(OrderContext context) => Console.WriteLine("Order canceled.");

        public void Pending(OrderContext context) => Console.WriteLine("Order was canceled. Status cannot be changed.");

        public void Processing(OrderContext context) => Console.WriteLine("Order was canceled. Status cannot be changed.");

        public void Shipped(OrderContext context) => Console.WriteLine("Order was canceled. Status cannot be changed.");
    }
}
