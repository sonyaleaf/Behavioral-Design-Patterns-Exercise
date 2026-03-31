using System;
using System.Collections.Generic;
using System.Text;

namespace Module8
{
    public interface IOrderRepository
    {
        IEnumerable<Order> GetAll();
        Order? GetById(int id);
        void Add(Order order);
        void Remove(int id);
    }
}
