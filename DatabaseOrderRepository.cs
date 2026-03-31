using System;
using System.Collections.Generic;
using System.Text;

namespace Module8
{
    public class DatabaseOrderRepository : IOrderRepository
    {
        public void Add(Order order)
        {
            // A SQL string would be created here to add the Order to the database
            // Another class would be called that handles connecting to the DB and executing the SQL
            throw new NotImplementedException();
        }

        public IEnumerable<Order> GetAll()
        {
            // A SQL string would be created here to get all orders from the database
            // Another class would be called that handles connecting to the DB and executing the SQL
            throw new NotImplementedException();
        }

        public Order? GetById(int id)
        {
            // A SQL string would be created here to get the Order from the database
            // Another class would be called that handles connecting to the DB and executing the SQL
            throw new NotImplementedException();
        }

        public void Remove(int id)
        {
            // A SQL string would be created here to remove the Order by id from the database
            // Another class would be called that handles connecting to the DB and executing the SQL
            throw new NotImplementedException();
        }
    }
}
