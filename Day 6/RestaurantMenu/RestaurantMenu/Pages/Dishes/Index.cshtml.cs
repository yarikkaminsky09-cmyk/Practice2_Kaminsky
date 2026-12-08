using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using RestaurantMenu.Data;
using RestaurantMenu.Models;
using Microsoft.EntityFrameworkCore;

namespace RestaurantMenu.Pages.Dishes
{
    public class IndexModel : PageModel
    {
        private readonly AppDbContext _db;

        public IndexModel(AppDbContext db)
        {
            _db = db;
        }

        public List<Dish> Dishes { get; set; } = new();

        [BindProperty(SupportsGet = true)]
        public string ViewMode { get; set; } = "table";

        public async Task OnGetAsync()
        {
            Dishes = await _db.Dishes
                .Include(d => d.DishCategory)
                .OrderBy(d => d.DishCategory!.SortOrder)
                .ThenBy(d => d.Name)
                .ToListAsync();
        }
    }
}
