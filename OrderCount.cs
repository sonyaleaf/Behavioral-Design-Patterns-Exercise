using System;
using System.Collections.Generic;
using System.Text;

namespace Module8
{
    public class OrderCount : IOrderComponent
    {
        public void Accept(IOrderVisitor visitor) => visitor.Visit(this);
    }
}
