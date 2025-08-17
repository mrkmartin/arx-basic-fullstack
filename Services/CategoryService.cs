using CategoryAssignment.Models;
using CategoryAssignment.Repositories.Interfaces;

namespace CategoryAssignment.Services;

public class CategoryService : ICategoryService
{
    private readonly ICategoryRepository _repository;

    public CategoryService(ICategoryRepository repository)
    {
        _repository = repository;
    }
    public async Task<List<Category>> GetAllCategoriesAsync()
    {
        return (await _repository.GetAllAsync()).ToList();
    }

    public async Task<Category> AddCategory(Category category)
    {
        return await _repository.AddAsync(category);
    }
}