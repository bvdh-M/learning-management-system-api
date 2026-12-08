using System;
namespace LMS.Dtos.Courses
{
	public sealed record CourseResponse(
        long Id,
        string Title,
        decimal Price,
        long CategoryId,
        decimal AverageRating,
        int RatingCount);
    
}

