using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using InternetShop.Services;

namespace InternetShop.Filters
{
    public class ValidateProductExistsFilter : IResourceFilter
    {
        private readonly IProductRepository _productRepository;

        public ValidateProductExistsFilter(IProductRepository productRepository)
        {
            _productRepository = productRepository;
        }

        public void OnResourceExecuting(ResourceExecutingContext context)
        {
            if (context.RouteData.Values.TryGetValue("id", out object? idObj) &&
                int.TryParse(idObj?.ToString(), out int id))
            {
                var product = _productRepository.GetById(id);
                if (product == null)
                {
                    context.Result = new RedirectToActionResult("ProductNotFound", "Home", null);
                }
            }
            else
            {
                context.Result = new RedirectToActionResult("ProductNotFound", "Home", null);
            }
        }

        public void OnResourceExecuted(ResourceExecutedContext context)
        {
        }
    }
}