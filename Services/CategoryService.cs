using FamWebProject.Interfaces;
using FamWebProject.Models;

namespace FamWebProject.Services
{
    public class CategoryService : ICategoryService
    {
        private static List<Category> _categories = new List<Category>
        {
            new Category { 
                Id = 1, 
                Name = "Electronics", 
                Description = "Latest gadgets and electronic devices", 
                IsActive = true,
                IconClass = "bi bi-laptop",
                Color = "primary",
                ProductCount = 15,
                CreatedDate = DateTime.Now.AddDays(-20)
            },
            new Category { 
                Id = 2, 
                Name = "Accessories", 
                Description = "Essential tech accessories and peripherals", 
                IsActive = true,
                IconClass = "bi bi-mouse",
                Color = "success",
                ProductCount = 28,
                CreatedDate = DateTime.Now.AddDays(-15)
            },
            new Category { 
                Id = 3, 
                Name = "Audio", 
                Description = "Headphones, speakers, and audio equipment", 
                IsActive = true,
                IconClass = "bi bi-headphones",
                Color = "info",
                ProductCount = 12,
                CreatedDate = DateTime.Now.AddDays(-10)
            },
            new Category { 
                Id = 4, 
                Name = "Wearables", 
                Description = "Smart watches and fitness trackers", 
                IsActive = false,
                IconClass = "bi bi-smartwatch",
                Color = "warning",
                ProductCount = 8,
                CreatedDate = DateTime.Now.AddDays(-5)
            }
        };

        public IEnumerable<Category> GetAll()
        {
            return _categories;
        }

        public Category? GetById(int id)
        {
            return _categories.FirstOrDefault(c => c.Id == id);
        }

        public void Create(Category category)
        {
            category.Id = _categories.Any() ? _categories.Max(c => c.Id) + 1 : 1;
            category.CreatedDate = DateTime.Now;
            _categories.Add(category);
        }
    }
}
