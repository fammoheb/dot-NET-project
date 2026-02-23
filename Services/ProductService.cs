using FamWebProject.Interfaces;
using FamWebProject.Models;

namespace FamWebProject.Services
{
    public class ProductService : IProductService
    {
        private static List<Product> _products = new List<Product>
        {
            new Product { 
                Id = 1, 
                Name = "Wireless Headphones", 
                Description = "Premium noise-canceling headphones with 30-hour battery life", 
                Price = 299.99m, 
                Stock = 15,
                ImageUrl = "https://images.unsplash.com/photo-1505740420928-5e560c06d30e?w=400",
                CategoryName = "Electronics",
                Rating = 4.5,
                IsFeatured = true,
                CreatedDate = DateTime.Now.AddDays(-10)
            },
            new Product { 
                Id = 2, 
                Name = "Smart Watch", 
                Description = "Advanced fitness tracker with heart rate monitoring", 
                Price = 249.99m, 
                Stock = 25,
                ImageUrl = "https://images.unsplash.com/photo-1523275335684-37898b6baf30?w=400",
                CategoryName = "Electronics",
                Rating = 4.8,
                IsFeatured = true,
                CreatedDate = DateTime.Now.AddDays(-5)
            },
            new Product { 
                Id = 3, 
                Name = "Laptop Stand", 
                Description = "Ergonomic aluminum laptop stand for better posture", 
                Price = 49.99m, 
                Stock = 50,
                ImageUrl = "https://images.unsplash.com/photo-1527864550417-7fd91fc51a46?w=400",
                CategoryName = "Accessories",
                Rating = 4.2,
                IsFeatured = false,
                CreatedDate = DateTime.Now.AddDays(-3)
            },
            new Product { 
                Id = 4, 
                Name = "Mechanical Keyboard", 
                Description = "RGB backlit mechanical keyboard with custom switches", 
                Price = 149.99m, 
                Stock = 30,
                ImageUrl = "https://images.unsplash.com/photo-1587829741301-dc798b83add3?w=400",
                CategoryName = "Electronics",
                Rating = 4.7,
                IsFeatured = false,
                CreatedDate = DateTime.Now.AddDays(-7)
            }
        };

        public IEnumerable<Product> GetAll()
        {
            return _products;
        }

        public Product? GetById(int id)
        {
            return _products.FirstOrDefault(p => p.Id == id);
        }

        public void Create(Product product)
        {
            product.Id = _products.Any() ? _products.Max(p => p.Id) + 1 : 1;
            product.CreatedDate = DateTime.Now;
            _products.Add(product);
        }
    }
}
