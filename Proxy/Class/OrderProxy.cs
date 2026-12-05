namespace Proxy
{
    public class OrderProxy : IOrderService
    {
        public const int MaxQuantity = 10;

        private Kitchen _kitchen;

        public UserRole Role { get; set; }
        public int AcceptedCount { get; private set; }
        public int RejectedCount { get; private set; }

        public bool IsKitchenCreated
        {
            get { return _kitchen != null; }
        }

        public OrderProxy()
        {
            Role = UserRole.Waiter;
        }

        public string AcceptOrder(Order order)
        {
            if (Role != UserRole.Waiter)
            {
                RejectedCount++;
                return "ВІДХИЛЕНО: тільки офіціант може приймати замовлення";
            }

            if (order.Quantity > MaxQuantity)
            {
                RejectedCount++;
                return "ВІДХИЛЕНО: максимум " + MaxQuantity + " порцій однієї страви";
            }

            if (_kitchen == null)
                _kitchen = new Kitchen();

            AcceptedCount++;
            return _kitchen.AcceptOrder(order);
        }

        public decimal GetTotal()
        {
            return _kitchen == null ? 0m : _kitchen.GetTotal();
        }

        public int GetOrdersCount()
        {
            return _kitchen == null ? 0 : _kitchen.GetOrdersCount();
        }
    }
}