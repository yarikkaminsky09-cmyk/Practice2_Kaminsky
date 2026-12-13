using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using RestaurantMenu.Data;
using RestaurantMenu.Models;

namespace RestaurantMenu.Pages.Dishes
{
    public class EditModel : PageModel
    {
        private readonly AppDbContext _db;
        public EditModel(AppDbContext db) => _db = db;

        [BindProperty]
        public Dish Dish { get; set; } = default!;

        public SelectList Categories { get; set; } = default!;

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null) return NotFound();

            var dish = await _db.Dishes.FirstOrDefaultAsync(m => m.Id == id);
            if (dish == null) return NotFound();

            Dish = dish;
            Categories = new SelectList(await _db.DishCategories.OrderBy(c => c.SortOrder).ToListAsync(), "Id", "Name");
            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (await _db.Dishes.AnyAsync(d => d.Id != Dish.Id && d.Name.ToLower() == Dish.Name.Trim().ToLower()))
            {
                ModelState.AddModelError("Dish.Name", "Інша страва з такою назвою вже існує.");
            }

            if (!ModelState.IsValid)
            {
                Categories = new SelectList(await _db.DishCategories.OrderBy(c => c.SortOrder).ToListAsync(), "Id", "Name");
                return Page();
            }

            var dishToUpdate = await _db.Dishes.FirstOrDefaultAsync(d => d.Id == Dish.Id);
            if (dishToUpdate == null)
            {
                TempData["ErrorMessage"] = "Страву було видалено іншим користувачем під час редагування.";
                return RedirectToPage("./Index");
            }

            _db.Entry(dishToUpdate).Property(d => d.RowVersion).OriginalValue = Dish.RowVersion;

            dishToUpdate.Name = Dish.Name.Trim();
            dishToUpdate.DishCategoryId = Dish.DishCategoryId;
            dishToUpdate.Weight = Dish.Weight;
            dishToUpdate.Price = Dish.Price;
            dishToUpdate.CookingTime = Dish.CookingTime;
            dishToUpdate.AddedDate = Dish.AddedDate;
            dishToUpdate.IsAvailable = Dish.IsAvailable;

            try
            {
                await _db.SaveChangesAsync();
                TempData["SuccessMessage"] = $"Зміни для страви «{dishToUpdate.Name}» збережено!";
                return RedirectToPage("./Index");
            }
            catch (DbUpdateConcurrencyException)
            {
                ModelState.AddModelError(string.Empty, "Конфлікт паралельних змін: цю страву вже змінив інший користувач. Оновіть сторінку та спробуйте ще раз.");
                Categories = new SelectList(await _db.DishCategories.OrderBy(c => c.SortOrder).ToListAsync(), "Id", "Name");
                return Page();
            }
        }
    }
}