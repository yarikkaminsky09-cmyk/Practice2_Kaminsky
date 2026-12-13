using RestaurantMenu.Models;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace RestaurantMenu.Models
{
    public class Dish
    {
        public int Id { get; set; }

        [Display(Name = "Назва страви")]
        [Required(ErrorMessage = "Поле «{0}» є обов'язковим для заповнення.")]
        [StringLength(100, MinimumLength = 2, ErrorMessage = "Поле «{0}» повинно містити від {2} до {1} символів.")]
        [RegularExpression(@"^[А-ЯІЇЄҐа-яіїєґA-Za-z0-9\s«»""'()-]+$", ErrorMessage = "Поле «{0}» містить недопустимі символи.")]
        public string Name { get; set; } = string.Empty;

        [Display(Name = "Вага (г)")]
        [Required(ErrorMessage = "Поле «{0}» є обов'язковим.")]
        [Range(10, 2000, ErrorMessage = "Поле «{0}» має бути в межах від {1} до {2} г.")]
        public int Weight { get; set; }

        [Display(Name = "Ціна")]
        [Required(ErrorMessage = "Поле «{0}» є обов'язковим.")]
        [Range(1, 5000, ErrorMessage = "Поле «{0}» має бути в межах від {1} до {2} грн.")]
        [Column(TypeName = "decimal(18,2)")]
        [DisplayFormat(DataFormatString = "{0:N2} грн")]
        public decimal Price { get; set; }

        [Display(Name = "Час приготування (хв)")]
        [Required(ErrorMessage = "Поле «{0}» є обов'язковим.")]
        [Range(1, 180, ErrorMessage = "Поле «{0}» має бути в межах від {1} до {2} хв.")]
        public int CookingTime { get; set; }

        [Display(Name = "Дата додавання")]
        [DataType(DataType.Date)]
        [DisplayFormat(DataFormatString = "{0:dd.MM.yyyy}")]
        public DateTime AddedDate { get; set; }

        [Display(Name = "В наявності")]
        public bool IsAvailable { get; set; }

        [Display(Name = "Категорія")]
        [Range(1, int.MaxValue, ErrorMessage = "Оберіть категорію зі списку.")]
        public int DishCategoryId { get; set; }
        public DishCategory? DishCategory { get; set; }
        [Timestamp]
        public byte[]? RowVersion { get; set; }
    }
}
