using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using RestaurantMenu.Models;

namespace RestaurantMenu.Pages.Dishes
{
    public class DetailsModel : PageModel
    {
        public Dish Dish { get; set; } = default!;

        public IActionResult OnGet(int id)
        {
            var found = DishStore.Find(id);
            if (found == null)
            {
                return NotFound();
            }

            Dish = found;
            return Page();
        }
    }
}
