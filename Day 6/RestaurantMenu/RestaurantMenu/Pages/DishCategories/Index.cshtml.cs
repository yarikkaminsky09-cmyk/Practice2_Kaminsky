using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using RestaurantMenu.Data;

namespace RestaurantMenu.Pages.DishCategories
{
    public class IndexModel : PageModel
    {
        private readonly AppDbContext _db;

        public IndexModel(AppDbContext db)
        {
            _db = db;
        }

        public record CategoryRow(int Id, string Name, int SortOrder, int DishCount);
        public List<CategoryRow> Rows { get; private set; } = new();

        public async Task OnGetAsync()
        {
            Rows = await _db.DishCategories
                .OrderBy(c => c.SortOrder)
                .ThenBy(c => c.Name)
                .Select(c => new CategoryRow(c.Id, c.Name, c.SortOrder, c.Dishes.Count))
                .ToListAsync();
        }
    }
}
