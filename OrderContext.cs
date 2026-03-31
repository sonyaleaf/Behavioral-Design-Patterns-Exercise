using System;
using System.Collections.Generic;
using System.Text;

namespace Module8
{
    public class OrderContext
    {
        private IOrderState _state;
        public OrderContext(IOrderState initialState) => _state = initialState;

        public void SetState(IOrderState state)
        {
            _state = state;
            Console.WriteLine($"Order state changed to: {state.GetType().Name}");
        }
        public IOrderState GetState() => _state;

        public void Pending() => _state.Pending(this);
        public void Processing() => _state.Processing(this);
        public void Shipped() => _state.Shipped(this);
        public void Canceled() => _state.Canceled(this);
    }
}
