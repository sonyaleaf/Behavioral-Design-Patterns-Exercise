using System;
using System.Collections.Generic;
using System.Text;

namespace Module8
{
    public interface IUpdateOrderStatus
    {
        void Update(IOrderState status);
    }
}
