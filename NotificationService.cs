using System;
using System.Collections.Generic;
using System.Text;

namespace Module8
{
    public class NotificationService : IOrderStatusNotifier
    {
        private readonly IOrderMediator _mediator;
        public List<IUpdateOrderStatus> _observers = new();

        public NotificationService(IOrderMediator mediator) 
        { 
            _mediator = mediator; 
        }

        public void NotifyCustomer() 
        {
            Notify(_mediator.Order.Context.GetState());
        }

        public void Attach(IUpdateOrderStatus observer) => _observers.Add(observer);
        public void Detach(IUpdateOrderStatus observer) => _observers.Remove(observer);
        public void Notify(IOrderState status)
        {
            foreach (var observer in _observers)
            {
                observer.Update(status);
                Console.WriteLine("Notifying customer...");
            }
        }
    }
}
