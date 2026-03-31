using System;
using System.Collections.Generic;
using System.Text;

namespace Module8
{
    public interface IOrderMediator
    {
        Order Order { get; set; }
        void Notify(object sender, string eventInfo);
    }
}
