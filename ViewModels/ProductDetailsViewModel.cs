using InternetShop.Models;

namespace InternetShop.ViewModels
{
    public class ProductDetailsViewModel
    {
        public Product Product { get; set; }
        public IEnumerable<Product> RecommendedProducts { get; set; }
    }
}