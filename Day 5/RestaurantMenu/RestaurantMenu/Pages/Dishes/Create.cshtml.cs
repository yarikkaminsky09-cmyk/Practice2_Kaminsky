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
            if (!ModelState.IsValid)
            {
                return Page();
            }

            if (DishStore.GetAll().Any(d => d.Name.Trim().Equals(Dish.Name.Trim(), StringComparison.OrdinalIgnoreCase)))
            {
                ModelState.AddModelError("Dish.Name", "Страва з такою назвою вже існує в меню.");
                ModelState.AddModelError(string.Empty, "Не вдалося зберегти запис: виявлено дублікат назви страви.");
                return Page();
            }

            DishStore.Add(Dish);
            TempData["SuccessMessage"] = $"Страву «{Dish.Name}» успішно додано до меню!";
            return RedirectToPage("./Index");
        }
    }
}
