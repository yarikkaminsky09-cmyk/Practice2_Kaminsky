using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using RestaurantMenu.Models;

namespace RestaurantMenu.Pages.Dishes
{
    public class IndexModel : PageModel
    {
        public List<Dish> Dishes { get; set; } = new();

        [BindProperty(SupportsGet = true)]
        public string ViewMode { get; set; } = "table";

        public void OnGet()
        {
            Dishes = DishStore.GetAll();
        }

        public IActionResult OnPostDelete(int id)
        {
            var dish = DishStore.Find(id);
            if (dish != null)
            {
                DishStore.Remove(id);
                TempData["SuccessMessage"] = $"Страву «{dish.Name}» видалено зі списку.";
            }
            return RedirectToPage();
        }
    }
}
