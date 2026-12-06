namespace RestaurantMenu.Models
{
    public class Dish
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string CategoryName { get; set; } = string.Empty;
        public int Weight { get; set; }
        public decimal Price { get; set; }
        public int CookingTime { get; set; }
        public DateTime AddedDate { get; set; }
        public bool IsAvailable { get; set; }
    }
}
