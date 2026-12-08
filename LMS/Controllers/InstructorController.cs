using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading.Tasks;
using LMS.Dtos.Instructors;
using LMS.Services.Instructors;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

// For more information on enabling MVC for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace LMS.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class InstructorsController : ControllerBase
    {
        private readonly IInstructorDirectoryService _service;

        public InstructorsController(IInstructorDirectoryService service)
        {
            _service = service;
        }

        [Authorize(Roles = "Admin")]
        [HttpGet("course-assignment-options")]
        public async Task<ActionResult<List<InstructorOptionResponse>>>
            GetCourseAssignmentOptions(CancellationToken cancellationToken)
        {
            var instructors = await _service.GetCourseAssignmentOptionsAsync(
                cancellationToken);

            return Ok(instructors);
        }
    }
}

