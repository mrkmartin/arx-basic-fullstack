using CategoryAssignment.Commands.Dto;
using CategoryAssignment.Models;
using CategoryAssignment.Services;
using MediatR;

namespace CategoryAssignment.Commands.Handlers;

public class CreateCategoryHandler : IRequestHandler<CreateCategoryCommand, Category>
{
    private readonly ICategoryService  _categoryService;

    public CreateCategoryHandler(ICategoryService categoryService)
    {
        _categoryService = categoryService;
    }
    public async Task<Category> Handle(CreateCategoryCommand request, CancellationToken cancellationToken)
    {
        var category = new Category
        {
            Name = request.Name,
            Description = request.Description,
        };
        return await _categoryService.AddCategory(category);
    }
}