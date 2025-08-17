using CategoryAssignment.Models;

namespace CategoryAssignment.Services;

public interface ICategoryService
{
    Task<List<Category>> GetAllCategoriesAsync();
    Task<Category> AddCategory(Category category);
}