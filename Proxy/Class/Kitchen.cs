using System.Collections.Generic;
using System.Linq;
using System.Threading;

namespace Proxy
{
    public class Kitchen : IOrderService
    {
        private readonly List<Order> _orders = new List<Order>();

        public Kitchen()
        {
            Thread.Sleep(700);
        }

        public string AcceptOrder(Order order)
        {
            _orders.Add(order);
            return string.Format("Замовлення №{0}: стіл {1}, {2} x{3} = {4:N2} грн - прийнято кухнею",
                _orders.Count, order.Table, order.Dish, order.Quantity, order.Total);
        }

        public decimal GetTotal()
        {
            return _orders.Sum(o => o.Total);
        }

        public int GetOrdersCount()
        {
            return _orders.Count;
        }
    }
}