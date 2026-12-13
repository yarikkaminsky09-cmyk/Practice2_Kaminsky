namespace RestaurantMenu.Models
{
    public class OrderItem
    {
        public int DishId { get; set; }
        public string DishName { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public int Quantity { get; set; }
        public decimal Subtotal => Price * Quantity;
    }

    public static class Order
    {
        private static readonly List<OrderItem> _items = new();

        public static List<OrderItem> GetItems() => _items;

        public static decimal GetTotalSum() => _items.Sum(i => i.Subtotal);

        public static int GetTotalCount() => _items.Sum(i => i.Quantity);

        public static bool AddDish(Dish dish)
        {
            if (!dish.IsAvailable)
                return false;

            var existing = _items.FirstOrDefault(i => i.DishId == dish.Id);
            if (existing != null)
            {
                existing.Quantity++;
            }
            else
            {
                _items.Add(new OrderItem
                {
                    DishId = dish.Id,
                    DishName = dish.Name,
                    Price = dish.Price,
                    Quantity = 1
                });
            }
            return true;
        }

        public static void Clear() => _items.Clear();
    }
}