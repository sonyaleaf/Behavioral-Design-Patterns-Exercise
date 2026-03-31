using System;
using System.Collections.Generic;
using System.Text;

namespace Module8
{
    public class InMemoryOrderRepository : IOrderRepository
    {
        private readonly List<Order> _orders = new(); 

        public void Add(Order order) => _orders.Add(order);

        public IEnumerable<Order> GetAll() => _orders;

        public Order? GetById(int id) => _orders.FirstOrDefault(x => x.Id == id);

        public void Remove(int id)
        {
            var order = GetById(id);
            if (order != null) _orders.Remove(order);
        }
    }
}
