using System.Collections.Generic;

namespace Proxy
{
    public static class RestaurantMenu
    {
        public static readonly Dictionary<string, decimal> Items = new Dictionary<string, decimal>
        {
            { "Борщ", 85m },
            { "Вареники", 95m },
            { "Піца Маргарита", 150m },
            { "Салат Цезар", 120m },
            { "Стейк", 320m },
            { "Чай", 30m },
            { "Кава", 45m }
        };
    }
}