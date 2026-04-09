using Microsoft.AspNetCore.Mvc;
using InternetShop.Services;
using System.Linq;
using System.Threading.Tasks;

namespace InternetShop.ViewComponents
{
    public class CategoriesViewComponent : ViewComponent
    {
        private readonly IProductRepository _productRepo;

        public CategoriesViewComponent(IProductRepository productRepo)
        {
            _productRepo = productRepo;
        }

        public async Task<IViewComponentResult> InvokeAsync(string currentCategory)
        {
            var categories = _productRepo.GetAll()
                                .Select(p => p.Category)
                                .Distinct()
                                .OrderBy(c => c)
                                .ToList();

            ViewBag.CurrentCategory = currentCategory;
            return View(categories);
        }
    }
}