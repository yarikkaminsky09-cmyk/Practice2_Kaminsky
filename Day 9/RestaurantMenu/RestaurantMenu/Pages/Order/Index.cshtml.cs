using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using RestaurantMenu.Models;

namespace RestaurantMenu.Pages.Order
{
    public class IndexModel : PageModel
    {
        public List<OrderItem> Items { get; set; } = new();
        public decimal TotalSum { get; set; }

        public void OnGet()
        {
            Items = Models.Order.GetItems();
            TotalSum = Models.Order.GetTotalSum();
        }
        public IActionResult OnPostSubmit()
        {
            decimal finalSum = Models.Order.GetTotalSum();
            Models.Order.Clear();
            TempData["SuccessMessage"] = $"Ваше замовлення на суму {finalSum:N2} грн успішно відправлено! Очікуйте приготування.";
            return RedirectToPage();
        }
        public IActionResult OnPostClear()
        {
            Models.Order.Clear();
            TempData["SuccessMessage"] = "Замовлення успішно очищено.";
            return RedirectToPage();
        }
    }
}