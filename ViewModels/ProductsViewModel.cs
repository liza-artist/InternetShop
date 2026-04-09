using InternetShop.Models;

namespace InternetShop.ViewModels
{
    public class ProductsViewModel
    {
        public IEnumerable<Product> Products { get; set; }
        public string SearchString { get; set; }
        public string CurrentCategory { get; set; }
        public string SortOrder { get; set; }

        // Для пагинации
        public int PageNumber { get; set; }
        public int TotalPages { get; set; }
        public bool HasPreviousPage => PageNumber > 1;
        public bool HasNextPage => PageNumber < TotalPages;
    }
}