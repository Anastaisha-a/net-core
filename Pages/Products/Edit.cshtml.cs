using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Project1.Pages.Products
{
    public class EditModel : PageModel
    {
        [BindProperty]
        public string NameProduct { get; set; } = "";
        
        [BindProperty]
        public string CodeProduct { get; set; } = "";
        [BindProperty]
        public string QuantityProduct { get; set; } = "";
        public void OnGet()
        {
        }

       public void OnPost() 
       {
            var name = NameProduct;
            var code = CodeProduct;
            var quantity = QuantityProduct;

        }
    }
}
