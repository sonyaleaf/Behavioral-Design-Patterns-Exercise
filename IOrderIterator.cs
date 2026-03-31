using System;
using System.Collections.Generic;
using System.Text;

namespace Module8
{
    public interface IOrderIterator
    {
        bool HasNext();
        Order Next();
    }
}
