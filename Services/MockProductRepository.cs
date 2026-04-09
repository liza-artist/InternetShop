using System;
using System.Collections.Generic;
using System.Linq;
using InternetShop.Models;

namespace InternetShop.Services
{
    public class MockProductRepository : IProductRepository
    {
        private static List<Product> _products = new List<Product>
        {
            new Product { Id = 1, Name = "Смартфон X100", Price = 29990, Description = "Отличный смартфон с большим экраном.", Category = "Electronics", StockCount = 10 },
            new Product { Id = 2, Name = "Ноутбук Pro 15", Price = 59990, Description = "Мощный ноутбук для работы и игр.", Category = "Electronics", StockCount = 5 },
            new Product { Id = 3, Name = "Наушники AirSound", Price = 4990, Description = "Беспроводные наушники с шумоподавлением.", Category = "Electronics", StockCount = 20 },
            new Product { Id = 4, Name = "Умные часы FitBand", Price = 7490, Description = "Отслеживайте активность и сон.", Category = "Electronics", StockCount = 8 },
            new Product { Id = 5, Name = "Футболка хлопок", Price = 990, Description = "Удобная хлопковая футболка.", Category = "Clothing", StockCount = 30 },
            new Product { Id = 6, Name = "Джинсы классические", Price = 2990, Description = "Классические джинсы синего цвета.", Category = "Clothing", StockCount = 15 },
        };

        public IEnumerable<Product> GetAll() => _products;

        public Product GetById(int id) => _products.FirstOrDefault(p => p.Id == id);

        public IEnumerable<Product> GetByCategory(string category) =>
            _products.Where(p => p.Category == category);

        public IEnumerable<Product> Search(string query) =>
            _products.Where(p => p.Name.Contains(query, StringComparison.OrdinalIgnoreCase));

        public void Add(Product product)
        {
            int newId = _products.Any() ? _products.Max(p => p.Id) + 1 : 1;
            product.Id = newId;
            _products.Add(product);
        }

        public void Update(Product product)
        {
            var existing = GetById(product.Id);
            if (existing != null)
            {
                existing.Name = product.Name;
                existing.Description = product.Description;
                existing.Price = product.Price;
                existing.Category = product.Category;
                existing.ImageUrl = product.ImageUrl;
                existing.StockCount = product.StockCount;
            }
        }

        public void Delete(int id)
        {
            var product = GetById(id);
            if (product != null)
                _products.Remove(product);
        }
    }
}