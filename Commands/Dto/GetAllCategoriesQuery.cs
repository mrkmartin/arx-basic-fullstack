using CategoryAssignment.Models;
using MediatR;

namespace CategoryAssignment.Commands.Dto;

public class GetAllCategoriesQuery : IRequest<IEnumerable<Category>>
{
}