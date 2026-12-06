namespace RestaurantMenu.Models
{
    public class DishStore
    {
        private static readonly List<Dish> _dishes = new()
        {
            new Dish { Id = 1, Name = "Борщ український з пампушками", CategoryName = "Перші страви", Weight = 350, Price = 145.00m, CookingTime = 20, AddedDate = new DateTime(2025, 1, 15), IsAvailable = true },
            new Dish { Id = 2, Name = "Рулька свиняча запечена у меду", CategoryName = "Гарячі страви", Weight = 650, Price = 380.50m, CookingTime = 55, AddedDate = new DateTime(2025, 2, 10), IsAvailable = true },
            new Dish { Id = 3, Name = "Салат «Цезар» з куркою гриль", CategoryName = "Салати", Weight = 260, Price = 195.00m, CookingTime = 15, AddedDate = new DateTime(2025, 3, 5), IsAvailable = true },
            new Dish { Id = 4, Name = "Качка по-пекінськи з яблуками", CategoryName = "Гарячі страви", Weight = 500, Price = 420.00m, CookingTime = 45, AddedDate = new DateTime(2025, 4, 12), IsAvailable = true },
            new Dish { Id = 5, Name = "Вареники з вишнею та сметаною", CategoryName = "Десерти", Weight = 280, Price = 130.00m, CookingTime = 18, AddedDate = new DateTime(2025, 5, 20), IsAvailable = true },
            new Dish { Id = 6, Name = "Стейк Рібай на вугіллі", CategoryName = "М'ясні страви", Weight = 320, Price = 490.00m, CookingTime = 35, AddedDate = new DateTime(2025, 6, 1), IsAvailable = false },
            new Dish { Id = 7, Name = "Узвар із сухофруктів домашній", CategoryName = "Напої", Weight = 250, Price = 55.00m, CookingTime = 5, AddedDate = new DateTime(2025, 6, 14), IsAvailable = true }
        };

        public static List<Dish> GetAll() => _dishes;

        public static Dish? Find(int id) => _dishes.FirstOrDefault(d => d.Id == id);

        public static void Add(Dish dish)
        {
            dish.Id = _dishes.Any() ? _dishes.Max(d => d.Id) + 1 : 1;
            _dishes.Add(dish);
        }

        public static bool Remove(int id)
        {
            var dish = Find(id);
            if (dish == null) return false;
            _dishes.Remove(dish);
            return true;
        }
    }
}
