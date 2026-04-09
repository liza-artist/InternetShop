using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace InternetShop.ViewComponents
{
    public class CartWidgetViewComponent : ViewComponent
    {
       
        public async Task<IViewComponentResult> InvokeAsync()
        {
            // Имитация получения количества товаров в корзине
            int itemCount = 3; 
            return View(itemCount);
        }
    }
}