using System;
using System.Collections.Generic;
using System.Text;

namespace Module8
{
    public class OrderArray : IOrderCollection
    {
        private List<Order> _orders = new();
        public IOrderIterator CreateIterator() => new OrderIterator(_orders);
        public void AddOrder(Order order) => _orders.Add(order);
    }
}
