using FamWebProject.Models;

namespace FamWebProject.Interfaces
{
    public interface IProductService
    {
        IEnumerable<Product> GetAll();
        Product? GetById(int id);
        void Create(Product product);
    }
}
