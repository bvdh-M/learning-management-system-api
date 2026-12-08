using System;
namespace LMS.Services.Courses
{
	public sealed class InvalidCourseReferenceException:Exception
	{
        public InvalidCourseReferenceException(string message)
            : base(message)
        {
        }
    }
}

