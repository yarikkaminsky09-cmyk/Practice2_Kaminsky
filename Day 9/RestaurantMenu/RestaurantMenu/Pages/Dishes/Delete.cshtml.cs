using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using RestaurantMenu.Data;
using RestaurantMenu.Models;

namespace RestaurantMenu.Pages.Dishes
{
    public class DeleteModel : PageModel
    {
        private readonly AppDbContext _db;
        public DeleteModel(AppDbContext db) => _db = db;

        [BindProperty]
        public Dish Dish { get; set; } = default!;

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null) return NotFound();

            var dish = await _db.Dishes
                .Include(d => d.DishCategory)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (dish == null) return NotFound();

            Dish = dish;
            return Page();
        }

        public async Task<IActionResult> OnPostAsync(int? id)
        {
            if (id == null) return NotFound();

            var dish = await _db.Dishes.FindAsync(id);
            if (dish != null)
            {
                string deletedName = dish.Name;
                _db.Dishes.Remove(dish);
                await _db.SaveChangesAsync();
                TempData["SuccessMessage"] = $"Страву «{deletedName}» видалено з бази даних.";
            }

            return RedirectToPage("./Index");
        }
    }
}