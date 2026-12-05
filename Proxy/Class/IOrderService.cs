namespace Proxy
{
    public interface IOrderService
    {
        string AcceptOrder(Order order);
        decimal GetTotal();
        int GetOrdersCount();
    }
}