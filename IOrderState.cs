using System;
using System.Collections.Generic;
using System.Text;

namespace Module8
{
    public interface IOrderState
    {
        void Pending(OrderContext context);
        void Processing(OrderContext context);
        void Shipped(OrderContext context);
        void Canceled(OrderContext context);
    }
}
