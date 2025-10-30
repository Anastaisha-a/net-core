using Project1.Helpers;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Project1.Pages.Products
{
    public class EditClassModel : PageModel
    {
        [BindProperty]
        public Product MyProduct { get; set; } = new Product();
        public void OnGet(int Id)
        {
            var localproduct = FakeDatabase._products.Where(x => x.Id == Id).FirstOrDefault();
            if (localproduct != null)
            {
                MyProduct = localproduct;
            }
        }

        public IActionResult OnPost()
        {
            var localproduct = FakeDatabase._products.Where(x => x.Id == MyProduct.Id).FirstOrDefault();
            if (localproduct != null && MyProduct.Price > 1000)
            {
                localproduct.Name = MyProduct.Name;
                localproduct.Price = MyProduct.Price;
                localproduct.Quantity = MyProduct.Quantity;
                TempData["Response"] = "Товар отредактирован";
            }
            else
            {
                TempData["Response"] = "Товар не сохранен";
            }
            return RedirectToPage("Index");
        }
    }
}
