using CategoryAssignment.Commands.Dto;
using CategoryAssignment.Services;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace CategoryAssignment.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CategoryController : ControllerBase
{
  private readonly ICategoryService _service;
  private readonly IMediator _mediator;

  public CategoryController(ICategoryService service, IMediator mediator)
  {
    _service = service;
    _mediator = mediator;
  }

  [HttpGet]
  [Route("get-all-categories")]
  public async Task<IActionResult> GetAllCategories()
  {
    var result = await _service.GetAllCategoriesAsync();
    return  Ok(result);
  }

  [HttpPost]
  [Route("create-category")]
  public async Task<IActionResult> CreateCategory([FromBody] CreateCategoryCommand command)
  {
    var result = await _mediator.Send(new CreateCategoryCommand{Name = command.Name, Description = command.Description});
    return Ok(result);
  }
  
}