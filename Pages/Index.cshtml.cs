using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Project1.Pages
{
    public class IndexModel : PageModel
    {
        public string MyText = "Новый текст!";
        public string MyText2 = "Новый текст!";


        public void OnGet()
        {
            MyText = "Удивительный мир!";
            MyText2 = "Текстовый тест №2";
            int a = 22;
            int b = 7;
            int summ = a + b;
            int summ2 = summ * 2;

            MyText = $"Результат: {summ}";
            MyText2 = $"Результат №2: {summ2}";
        }
    }
}
