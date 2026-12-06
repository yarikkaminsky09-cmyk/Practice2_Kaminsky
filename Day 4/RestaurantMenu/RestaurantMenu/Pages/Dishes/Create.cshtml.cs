using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using RestaurantMenu.Models;

namespace RestaurantMenu.Pages.Dishes
{
    public class CreateModel : PageModel
    {
        [BindProperty]
        public Dish Dish { get; set; } = new()
        {
            AddedDate = DateTime.Today,
            IsAvailable = true
        };

        public void OnGet()
        {
        }

        public IActionResult OnPost()
        {
            if (Dish.Weight <= 0)
            {
                ModelState.AddModelError("Dish.Weight", "Вага порції повинна бути більшою за 0 г.");
            }

            if (string.IsNullOrWhiteSpace(Dish.Name))
            {
                ModelState.AddModelError("Dish.Name", "Введіть назву страви.");
            }

            if (!ModelState.IsValid)
            {
                return Page();
            }

            DishStore.Add(Dish);
            TempData["SuccessMessage"] = $"Страву «{Dish.Name}» успішно додано до меню!";
            return RedirectToPage("./Index");
        }
    }
}
