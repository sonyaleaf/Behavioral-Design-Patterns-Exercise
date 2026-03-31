using System;
using System.Collections.Generic;
using System.Text;

namespace Module8
{
    public class OrderIterator : IOrderIterator
    {
        private readonly List<Order> _orders;
        private int _position = 0;
        public OrderIterator(List<Order> orders) => _orders = orders;

        public bool HasNext() => _position < _orders.Count;

        public Order Next() => _orders[_position++];
    }
}
