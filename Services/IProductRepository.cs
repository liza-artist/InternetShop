using InternetShop.Models;

namespace InternetShop.Services
{
    public interface IProductRepository
    {
        IEnumerable<Product> GetAll();
        Product GetById(int id);
        IEnumerable<Product> GetByCategory(string category);
        IEnumerable<Product> Search(string query);
        void Add(Product product);
        void Update(Product product);
        void Delete(int id);
    }
}