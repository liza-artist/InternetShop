using Microsoft.AspNetCore.Mvc;
using InternetShop.Services;
using System.Linq;
using System.Threading.Tasks;

namespace InternetShop.ViewComponents
{
    public class RecommendedProductsViewComponent : ViewComponent
    {
        private readonly IProductRepository _productRepo;

        public RecommendedProductsViewComponent(IProductRepository productRepo)
        {
            _productRepo = productRepo;
        }

        public async Task<IViewComponentResult> InvokeAsync(int currentProductId, int take = 3)
        {
            var currentProduct = _productRepo.GetById(currentProductId);
            if (currentProduct == null)
                return Content("");

            
            var recommendations = _productRepo.GetAll()
                .Where(p => p.Category == currentProduct.Category && p.Id != currentProductId)
                .OrderBy(p => Guid.NewGuid()) 
                .Take(take)
                .ToList();

            return View(recommendations);
        }
    }
}