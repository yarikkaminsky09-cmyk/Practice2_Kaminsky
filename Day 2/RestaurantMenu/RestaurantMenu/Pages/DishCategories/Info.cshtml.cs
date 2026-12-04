using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace RestaurantMenu.Pages.DishCategories
{
    public class InfoModel : PageModel
    {
        public string? CategoryName { get; set; }
        public void OnGet(string? category)
        {
            CategoryName = category;
        }
    }
}
