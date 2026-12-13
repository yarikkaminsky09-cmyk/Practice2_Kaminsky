using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using RestaurantMenu.Data;
using RestaurantMenu.Models;

namespace RestaurantMenu.Pages.Dishes
{
    public class CreateModel : PageModel
    {
        private readonly AppDbContext _db;
        public CreateModel(AppDbContext db) => _db = db;

        [BindProperty]
        public Dish Dish { get; set; } = new()
        {
            AddedDate = DateTime.Today,
            IsAvailable = true
        };

        public SelectList Categories { get; set; } = default!;

        public async Task<IActionResult> OnGetAsync()
        {
            Categories = new SelectList(await _db.DishCategories.OrderBy(c => c.SortOrder).ToListAsync(), "Id", "Name");
            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (await _db.Dishes.AnyAsync(d => d.Name.ToLower() == Dish.Name.Trim().ToLower()))
            {
                ModelState.AddModelError("Dish.Name", "Страва з такою назвою вже існує в базі даних.");
            }

            if (!ModelState.IsValid)
            {
                Categories = new SelectList(await _db.DishCategories.OrderBy(c => c.SortOrder).ToListAsync(), "Id", "Name");
                return Page();
            }

            _db.Dishes.Add(Dish);
            await _db.SaveChangesAsync();

            TempData["SuccessMessage"] = $"Страву «{Dish.Name}» успішно додано до бази даних!";
            return RedirectToPage("./Index");
        }
    }
}