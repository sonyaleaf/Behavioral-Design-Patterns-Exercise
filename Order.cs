using System;
using System.Collections.Generic;
using System.Text;

namespace Module8
{
    public class Order : IUpdateOrderStatus
    {
        public int Id { get; set; }
        public OrderContext Context { get; set; } = new OrderContext(new PendingState());

        public void Update(IOrderState status)
        {
            Context.SetState(status);
        }
    }
}
