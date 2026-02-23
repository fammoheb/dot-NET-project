using FamWebProject.Models;

namespace FamWebProject.Interfaces
{
    public interface ICategoryService
    {
        IEnumerable<Category> GetAll();
        Category? GetById(int id);
        void Create(Category category);
    }
}
