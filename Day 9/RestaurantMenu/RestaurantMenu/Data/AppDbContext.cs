using Microsoft.EntityFrameworkCore;
using RestaurantMenu.Models;

namespace RestaurantMenu.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<DishCategory> DishCategories => Set<DishCategory>();
        public DbSet<Dish> Dishes => Set<Dish>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Dish>()
                .HasIndex(d => d.Name)
                .IsUnique();

            modelBuilder.Entity<Dish>()
                .HasOne(d => d.DishCategory)
                .WithMany(c => c.Dishes)
                .HasForeignKey(d => d.DishCategoryId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<DishCategory>().HasData(
                new DishCategory { Id = 1, Name = "Перші страви", SortOrder = 1 },
                new DishCategory { Id = 2, Name = "Гарячі страви", SortOrder = 2 },
                new DishCategory { Id = 3, Name = "Салати", SortOrder = 3 },
                new DishCategory { Id = 4, Name = "Десерти та напої", SortOrder = 4 }
            );

            modelBuilder.Entity<Dish>().HasData(
                new Dish { Id = 1, Name = "Борщ український з пампушками", Weight = 350, Price = 145.00m, CookingTime = 20, AddedDate = new DateTime(2025, 1, 15), IsAvailable = true, DishCategoryId = 1 },
                new Dish { Id = 2, Name = "Бограч закарпатський гострий", Weight = 400, Price = 185.00m, CookingTime = 35, AddedDate = new DateTime(2025, 1, 20), IsAvailable = true, DishCategoryId = 1 },
                new Dish { Id = 3, Name = "Солянка м'ясна збірна", Weight = 350, Price = 165.00m, CookingTime = 25, AddedDate = new DateTime(2025, 2, 1), IsAvailable = true, DishCategoryId = 1 },
                new Dish { Id = 4, Name = "Рулька свиняча запечена у меду", Weight = 650, Price = 380.50m, CookingTime = 55, AddedDate = new DateTime(2025, 2, 10), IsAvailable = true, DishCategoryId = 2 },
                new Dish { Id = 5, Name = "Качка по-пекінськи з яблуками", Weight = 500, Price = 420.00m, CookingTime = 45, AddedDate = new DateTime(2025, 4, 12), IsAvailable = true, DishCategoryId = 2 },
                new Dish { Id = 6, Name = "Стейк Рібай на вугіллі", Weight = 320, Price = 490.00m, CookingTime = 35, AddedDate = new DateTime(2025, 6, 1), IsAvailable = false, DishCategoryId = 2 },
                new Dish { Id = 7, Name = "Салат «Цезар» з куркою гриль", Weight = 260, Price = 195.00m, CookingTime = 15, AddedDate = new DateTime(2025, 3, 5), IsAvailable = true, DishCategoryId = 3 },
                new Dish { Id = 8, Name = "Салат Грецький з сиром Фета", Weight = 250, Price = 155.00m, CookingTime = 10, AddedDate = new DateTime(2025, 3, 18), IsAvailable = true, DishCategoryId = 3 },
                new Dish { Id = 9, Name = "Вареники з вишнею та сметаною", Weight = 280, Price = 130.00m, CookingTime = 18, AddedDate = new DateTime(2025, 5, 20), IsAvailable = true, DishCategoryId = 4 },
                new Dish { Id = 10, Name = "Узвар із сухофруктів домашній", Weight = 250, Price = 55.00m, CookingTime = 5, AddedDate = new DateTime(2025, 6, 14), IsAvailable = true, DishCategoryId = 4 },
                new Dish { Id = 11, Name = "Крем-суп грибний з грінками", Weight = 300, Price = 140.00m, CookingTime = 20, AddedDate = new DateTime(2025, 7, 1), IsAvailable = true, DishCategoryId = 1 },
                new Dish { Id = 12, Name = "Деруни зі сметаною та шкварками", Weight = 320, Price = 150.00m, CookingTime = 25, AddedDate = new DateTime(2025, 7, 5), IsAvailable = true, DishCategoryId = 2 },
                new Dish { Id = 13, Name = "Банош з бринзою та грибами", Weight = 350, Price = 175.00m, CookingTime = 30, AddedDate = new DateTime(2025, 7, 10), IsAvailable = false, DishCategoryId = 2 },
                new Dish { Id = 14, Name = "Салат Олів'є з яловичиною", Weight = 270, Price = 160.00m, CookingTime = 15, AddedDate = new DateTime(2025, 7, 12), IsAvailable = true, DishCategoryId = 3 },
                new Dish { Id = 15, Name = "Сирники зі сметаною та ягодами", Weight = 240, Price = 135.00m, CookingTime = 20, AddedDate = new DateTime(2025, 7, 15), IsAvailable = true, DishCategoryId = 4 }
            );
        }
    }
}