
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using LMS.Dtos.Courses;
using LMS.Services.Courses;
using Microsoft.AspNetCore.Antiforgery;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

// For more information on enabling MVC for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace LMS.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CoursesController : ControllerBase
    {
        private readonly ICourseService _service;
        private readonly IAntiforgery _antiforgery;

        public CoursesController(ICourseService service, IAntiforgery antiforgery)
        {
            _service = service;
            _antiforgery = antiforgery;
        }

        [HttpGet]
        public async Task<ActionResult<List<CourseResponse>>> GetAll(
           CancellationToken cancellationToken)
        {
            var courses = await _service.GetAllAsync(cancellationToken);
            return Ok(courses);
        }

        [HttpGet("{id:long}")]
        public async Task<ActionResult<CourseResponse>> GetById(
            long id,
            CancellationToken cancellationToken)
        {
            var course = await _service.GetByIdAsync(id, cancellationToken);

            if (course is null)
            {
                return NotFound();
            }

            return Ok(course);
        }


        [Authorize(Roles = "Admin,Instructor")]
        [HttpPost]
        public async Task<ActionResult<CourseResponse>> Create(
    CreateCourseRequest request,
    CancellationToken cancellationToken,
    [FromHeader(Name = "X-CSRF-TOKEN")] string? csrfToken)
        {
            if (string.IsNullOrWhiteSpace(csrfToken) ||
                !await _antiforgery.IsRequestValidAsync(HttpContext))
            {
                return BadRequest(new ProblemDetails
                {
                    Status = StatusCodes.Status400BadRequest,
                    Title = "Invalid anti-forgery token.",
                    Detail = "A valid anti-forgery token is required."
                });
            }

            long instructorUserId;

            if (User.IsInRole("Admin"))
            {
                if (request.InstructorUserId is null)
                {
                    return BadRequest(new ProblemDetails
                    {
                        Status = StatusCodes.Status400BadRequest,
                        Title = "Instructor is required.",
                        Detail = "An Admin must choose an Instructor for the course."
                    });
                }

                instructorUserId = request.InstructorUserId.Value;
            }
            else
            {
                var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

                if (!long.TryParse(userId, out instructorUserId))
                {
                    return Unauthorized();
                }
            }

            var course = await _service.CreateAsync(
                request,
                instructorUserId,
                cancellationToken);

            return CreatedAtAction(
                nameof(GetById),
                new { id = course.Id },
                course);
        }

        [Authorize(Roles = "Admin,Instructor")]
        [HttpPut("{id:long}")]
        public async Task<ActionResult<CourseResponse>> Update(
            long id,
            UpdateCourseRequest request,
            CancellationToken cancellationToken,
            [FromHeader(Name = "X-CSRF-TOKEN")] string? csrfToken)
        {
            if (string.IsNullOrWhiteSpace(csrfToken) ||
                !await _antiforgery.IsRequestValidAsync(HttpContext))
            {
                return BadRequest(new ProblemDetails
                {
                    Status = StatusCodes.Status400BadRequest,
                    Title = "Invalid anti-forgery token.",
                    Detail = "A valid anti-forgery token is required."
                });
            }

            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (!long.TryParse(userId, out var requesterUserId))
            {
                return Unauthorized();
            }

            var course = await _service.UpdateAsync(
                id,
                request,
                requesterUserId,
                User.IsInRole("Admin"),
                cancellationToken);

            if (course is null)
            {
                return NotFound();
            }

            return Ok(course);
        }


        [Authorize(Roles = "Admin,Instructor")]
        [HttpDelete("{id:long}")]
        public async Task<IActionResult> Delete(
            long id,
            CancellationToken cancellationToken,
            [FromHeader(Name = "X-CSRF-TOKEN")] string? csrfToken)
        {
            if (string.IsNullOrWhiteSpace(csrfToken) ||
                !await _antiforgery.IsRequestValidAsync(HttpContext))
            {
                return BadRequest(new ProblemDetails
                {
                    Status = StatusCodes.Status400BadRequest,
                    Title = "Invalid anti-forgery token.",
                    Detail = "A valid anti-forgery token is required."
                });
            }

            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (!long.TryParse(userId, out var requesterUserId))
            {
                return Unauthorized();
            }

            var result = await _service.DeleteAsync(
                id,
                requesterUserId,
                User.IsInRole("Admin"),
                cancellationToken);

            if (result == CourseDeleteResult.NotFound)
            {
                return NotFound();
            }

            if (result == CourseDeleteResult.InUse)
            {
                return Conflict(new ProblemDetails
                {
                    Status = StatusCodes.Status409Conflict,
                    Title = "Course is in use.",
                    Detail = "Courses with content, enrollments, or ratings cannot be deleted."
                });
            }

            return NoContent();
        }
    }



    
}

