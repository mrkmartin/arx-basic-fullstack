using CategoryAssignment.db;
using CategoryAssignment.Models;
using CategoryAssignment.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace CategoryAssignment.Repositories;

public class CategoryRepository : ICategoryRepository
{
    private readonly ApplicationDatabase _context;

    public CategoryRepository(ApplicationDatabase context)
    {
        _context = context;
    }
    public async Task<IEnumerable<Category>> GetAllAsync()
    {
        return await _context.Categories.ToListAsync();
    }

    public async Task<Category> AddAsync(Category category)
    {
        if (string.IsNullOrEmpty(category.Name))
        {
            throw new ArgumentException("Name cannot be null or empty");
        }
        
        var categoryNew = new Category
        {
            Id = category.Id,
            Name = category.Name,
            Description = category.Description,
            CreatedDate = DateTime.UtcNow
        };
        await _context.Categories.AddAsync(categoryNew);
        await _context.SaveChangesAsync();
        return categoryNew;
    }
}