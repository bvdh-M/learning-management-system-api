using System;
using LMS.Dtos.Instructors;

namespace LMS.Services.Instructors
{
	public interface IInstructorDirectoryService
	{
        Task<List<InstructorOptionResponse>> GetCourseAssignmentOptionsAsync(
            CancellationToken cancellationToken);
    }
}

