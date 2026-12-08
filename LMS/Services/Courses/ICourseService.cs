using System;
using LMS.Dtos.Courses;

namespace LMS.Services.Courses
{
	public interface ICourseService
	{
        Task<List<CourseResponse>> GetAllAsync(CancellationToken cancellationToken);

        Task<CourseResponse?> GetByIdAsync(long id,CancellationToken cancellationToken);

        Task<CourseResponse> CreateAsync(CreateCourseRequest request,long instructorUserId,CancellationToken cancellationToken);

        Task<CourseResponse?> UpdateAsync(
            long id,
            UpdateCourseRequest request,
            long requesterUserId,
            bool isAdmin,
            CancellationToken cancellationToken);

        Task<CourseDeleteResult> DeleteAsync(
            long id,
            long requesterUserId,
            bool isAdmin,
            CancellationToken cancellationToken);
    }
}

