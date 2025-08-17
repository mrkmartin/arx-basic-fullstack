using CategoryAssignment.Models;
using MediatR;

namespace CategoryAssignment.Commands.Dto;

public class CreateCategoryCommand : IRequest<Category>
{
    public required string Name { get; set; }
    public string? Description { get; set; }
}