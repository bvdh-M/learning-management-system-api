using System;
using System.ComponentModel.DataAnnotations;

namespace LMS.Dtos.Courses
{
    public sealed record UpdateCourseRequest
    {
        [Required]
        [StringLength(200)]
        public required string Title { get; init; }

        [Range(0, double.MaxValue)]
        public required decimal Price { get; init; }

        [Range(1, long.MaxValue)]
        public required long CategoryId { get; init; }
    }
}

