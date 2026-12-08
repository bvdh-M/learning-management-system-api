using System;
namespace LMS.Dtos.Instructors
{
	
        public sealed record InstructorOptionResponse(
        long UserId,
        string Name,
        string? Email);
    
}

