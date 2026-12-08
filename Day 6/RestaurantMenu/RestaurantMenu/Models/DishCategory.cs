using System.ComponentModel.DataAnnotations;

namespace RestaurantMenu.Models
{
    public class DishCategory
    {
        public int Id { get; set; }

        [Display(Name = "Назва категорії")]
        [Required(ErrorMessage = "Поле «{0}» є обов'язковим.")]
        [StringLength(60, MinimumLength = 2, ErrorMessage = "Поле «{0}» має містити від {2} до {1} символів.")]
        public string Name { get; set; } = string.Empty;

        [Display(Name = "Порядок сортування")]
        public int SortOrder { get; set; }
        public List<Dish> Dishes { get; set; } = new();
    }
}
