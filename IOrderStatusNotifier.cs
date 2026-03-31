using System;
using System.Collections.Generic;
using System.Text;

namespace Module8
{
    public interface IOrderStatusNotifier
    {
        void Attach(IUpdateOrderStatus status);
        void Detach(IUpdateOrderStatus status);
        void Notify(IOrderState status);
    }
}
