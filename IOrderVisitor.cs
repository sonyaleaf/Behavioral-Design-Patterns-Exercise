using System;
using System.Collections.Generic;
using System.Text;

namespace Module8
{
    public interface IOrderVisitor
    {
        void Visit(OrderRevenue orderCost);
        void Visit(OrderCount orderCount);
    }
}
