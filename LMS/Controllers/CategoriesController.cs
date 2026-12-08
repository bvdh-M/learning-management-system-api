using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Antiforgery;
using Microsoft.AspNetCore.Authorization;
using LMS.Dtos.Categories;
using LMS.Services.Categories;
using Microsoft.AspNetCore.Mvc;

// For more information on enabling MVC for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace LMS.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CategoriesController : ControllerBase
    {

        private readonly ICategoryService _service;
        private readonly IAntiforgery _antiforgery;

        public CategoriesController(ICategoryService service, IAntiforgery antiforgery)
        {
            _service = service;
            _antiforgery = antiforgery;
        }

        [HttpGet]
        public async Task<ActionResult<List<CategoryResponse>>> GetAll(CancellationToken cancellationToken)
        {
            var categories = await _service.GetAllAsync(cancellationToken);
            return Ok(categories);
        }

        [HttpGet("{id:long}")]
        public async Task<ActionResult<CategoryResponse>> GetById(long id, CancellationToken cancellationToken)
        {
            var category = await _service.GetByIdAsync(id, cancellationToken);

            if(category is null)
            {
                return NotFound();
            }

            return Ok(category);
        }

        
        [Authorize(Roles = "Admin")]
        [HttpPost]
        public async Task<ActionResult<CategoryResponse>> Create(
            CreateCategoryRequest request,
            CancellationToken cancellationToken,
            [FromHeader(Name = "X-CSRF-TOKEN")] string? csrfToken)

        {
            if (string.IsNullOrWhiteSpace(csrfToken) ||!await _antiforgery.IsRequestValidAsync(HttpContext))
            {
                return BadRequest(new ProblemDetails
                {
                    Status = StatusCodes.Status400BadRequest,
                    Title = "Invalid anti-forgery token.",
                    Detail = "A valid anti-forgery token is required."
                });
            }

            var category = await _service.CreateAsync(request, cancellationToken);
            return CreatedAtAction(
                nameof(GetById),
                new {id = category.Id},
                category);
        }

        [Authorize(Roles = "Admin")]
        [HttpPut("{id:long}")]
        public async Task<ActionResult<CategoryResponse>> Update(long id, UpdateCategoryRequest request, CancellationToken cancellationToken, [FromHeader(Name = "X-CSRF-TOKEN")] string? csrfToken)
        {
            if (string.IsNullOrWhiteSpace(csrfToken) ||!await _antiforgery.IsRequestValidAsync(HttpContext))
            {
                return BadRequest(new ProblemDetails
                {
                    Status = StatusCodes.Status400BadRequest,
                    Title = "Invalid anti-forgery token.",
                    Detail = "A valid anti-forgery token is required."
                });
            }

            var category = await _service.UpdateAsync(id, request, cancellationToken);

            if(category is null)
            {
                return NotFound();

            }

            return Ok(category);
        }

        [Authorize(Roles = "Admin")]
        [HttpDelete("{id:long}")]
        public async Task<IActionResult> Delete(long id, CancellationToken cancellationToken, [FromHeader(Name = "X-CSRF-TOKEN")] string? csrfToken)
        {

            if (string.IsNullOrWhiteSpace(csrfToken) || !await _antiforgery.IsRequestValidAsync(HttpContext))
            {
                return BadRequest(new ProblemDetails
                {
                    Status = StatusCodes.Status400BadRequest,
                    Title = "Invalid anti-forgery token.",
                    Detail = "A valid anti-forgery token is required."
                });
            }

            var result = await _service.DeleteAsync(id, cancellationToken);

            if (result == CategoryDeleteResult.NotFound)
            {
                return NotFound();
            }

            if (result == CategoryDeleteResult.Deleted)
            {
                return NoContent();
            }

            return Conflict(new ProblemDetails
            {
                Status = StatusCodes.Status409Conflict,
                Title = "Category is in use.",
                Detail = "Reassign its courses before deleting this category."
            });
        }
    }
}

