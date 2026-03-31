using System;
using System.Collections.Generic;
using System.Text;

namespace Module8
{
    public class ReportVisitor : IOrderVisitor
    {
        public void Visit(OrderRevenue orderRevenue) => Console.WriteLine("Calculating revenue...");
        public void Visit(OrderCount orderCount) => Console.WriteLine("Counting orders...");
    }
}
