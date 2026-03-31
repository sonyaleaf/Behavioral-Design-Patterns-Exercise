using System;
using System.Collections.Generic;
using System.Text;

namespace Module8
{
    public class OrderMediator : IOrderMediator
    {
        public OrderMediator(Order order) => Order = order;

        public Order Order { get; set; } = new Order();
        public OrderService? OrderService { get; set; }
        public PaymentService? PaymentService { get; set; }
        public InventoryService? InventoryService { get; set; }
        public NotificationService? NotificationService { get; set; }

        public void Notify(object sender, string eventInfo)
        {
            if(eventInfo == "PlaceOrder")
            {
                InventoryService?.CheckInventory();
                PaymentService?.AuthorizePayment();
                NotificationService?.NotifyCustomer();
            }
        }
    }
}
