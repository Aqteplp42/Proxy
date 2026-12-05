namespace Proxy
{
    public class Order
    {
        public int Table { get; set; }
        public string Dish { get; set; }
        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }

        public decimal Total
        {
            get { return UnitPrice * Quantity; }
        }
    }
}