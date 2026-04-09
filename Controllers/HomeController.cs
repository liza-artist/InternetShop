using Microsoft.AspNetCore.Mvc;
using InternetShop.Models;
using InternetShop.Services;
using InternetShop.ViewModels;
using InternetShop.Filters;
using System.Linq;

namespace InternetShop.Controllers
{
    public class HomeController : Controller
    {
        private readonly IProductRepository _productRepository;

        public HomeController(IProductRepository productRepository)
        {
            _productRepository = productRepository;
        }

        public IActionResult Index()
        {
            return View();
        }

        [HttpGet]
        public IActionResult Products(string searchString, string category, string sortOrder, int page = 1)
        {
            var products = _productRepository.GetAll().AsQueryable();

            // Фильтрация
            if (!string.IsNullOrEmpty(searchString))
                products = products.Where(p => p.Name.Contains(searchString));
            if (!string.IsNullOrEmpty(category))
                products = products.Where(p => p.Category == category);

            // Сортировка
            sortOrder ??= "";
            switch (sortOrder)
            {
                case "name_desc":
                    products = products.OrderByDescending(p => p.Name);
                    break;
                case "price_asc":
                    products = products.OrderBy(p => p.Price);
                    break;
                case "price_desc":
                    products = products.OrderByDescending(p => p.Price);
                    break;
                default:
                    products = products.OrderBy(p => p.Name);
                    break;
            }

            // Пагинация
            int pageSize = 5;
            int totalItems = products.Count();
            var items = products.Skip((page - 1) * pageSize).Take(pageSize).ToList();

            var viewModel = new ProductsViewModel
            {
                Products = items,
                SearchString = searchString,
                CurrentCategory = category,
                SortOrder = sortOrder,
                PageNumber = page,
                TotalPages = (int)System.Math.Ceiling(totalItems / (double)pageSize)
            };

            return View(viewModel);
        }

        [HttpGet]
        [ServiceFilter(typeof(ValidateProductExistsFilter))]
        public IActionResult Details(int id)
        {
            var product = _productRepository.GetById(id);

            if (product == null)
                return RedirectToAction("ProductNotFound");

            var recommendations = _productRepository.GetAll()
                .Where(p => p.Category == product.Category && p.Id != id)
                .OrderBy(p => System.Guid.NewGuid())
                .Take(3)
                .ToList();

            var viewModel = new ProductDetailsViewModel
            {
                Product = product,
                RecommendedProducts = recommendations
            };

            return View(viewModel);
        }

        public IActionResult Contacts()
        {
            return View();
        }

        // Страница ошибки "Товар не найден"
        public IActionResult ProductNotFound()
        {
            Response.StatusCode = 404; 
            return View();
        }
    }
}