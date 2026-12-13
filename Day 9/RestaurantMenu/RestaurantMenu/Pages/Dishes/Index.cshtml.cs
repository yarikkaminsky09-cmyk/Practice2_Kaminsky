using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using RestaurantMenu.Data;
using RestaurantMenu.Models;

namespace RestaurantMenu.Pages.Dishes
{
    public class IndexModel : PageModel
    {
        private const int PageSize = 5;
        private readonly AppDbContext _db;

        public IndexModel(AppDbContext db) => _db = db;

        [BindProperty(SupportsGet = true)]
        public string? SearchString { get; set; }

        [BindProperty(SupportsGet = true)]
        public int? CategoryId { get; set; }

        [BindProperty(SupportsGet = true)]
        public bool OnlyAvailable { get; set; }

        [BindProperty(SupportsGet = true)]
        public string ViewMode { get; set; } = "table";

        public string? CurrentSort { get; set; }
        public string NameSort { get; set; } = "";
        public string PriceSort { get; set; } = "";

        public SelectList CategoryOptions { get; set; } = default!;
        public PaginatedList<Dish> Dishes { get; set; } = default!;

        public async Task OnGetAsync(string? sortOrder, int? pageIndex)
        {
            CurrentSort = sortOrder;
            NameSort = string.IsNullOrEmpty(sortOrder) ? "name_desc" : "";
            PriceSort = sortOrder == "price" ? "price_desc" : "price";

            CategoryOptions = new SelectList(
                await _db.DishCategories.OrderBy(c => c.SortOrder).ToListAsync(),
                "Id",
                "Name");

            IQueryable<Dish> query = _db.Dishes.Include(d => d.DishCategory);

            if (!string.IsNullOrWhiteSpace(SearchString))
            {
                string term = SearchString.Trim();
                query = query.Where(d => d.Name.Contains(term));
            }

            if (CategoryId.HasValue)
            {
                query = query.Where(d => d.DishCategoryId == CategoryId.Value);
            }

            if (OnlyAvailable)
            {
                query = query.Where(d => d.IsAvailable);
            }

            query = sortOrder switch
            {
                "name_desc" => query.OrderByDescending(d => d.Name),
                "price" => query.OrderBy(d => d.Price),
                "price_desc" => query.OrderByDescending(d => d.Price),
                _ => query.OrderBy(d => d.Name)
            };

            Dishes = await PaginatedList<Dish>.CreateAsync(query.AsNoTracking(), pageIndex ?? 1, PageSize);
        }
        public async Task<IActionResult> OnPostAddToOrderAsync(int id)
        {
            var dish = await _db.Dishes.FindAsync(id);
            if (dish == null) return NotFound();

            if (!Models.Order.AddDish(dish))
            {
                TempData["ErrorMessage"] = $"Страву «{dish.Name}» зараз немає в наявності — додати до замовлення неможливо!";
            }
            else
            {
                TempData["SuccessMessage"] = $"Страву «{dish.Name}» додано до замовлення! Поточна сума: {Models.Order.GetTotalSum():N2} грн.";
            }

            return RedirectToPage();
        }
    }
}