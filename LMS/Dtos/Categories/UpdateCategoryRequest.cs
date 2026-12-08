using System;
using System.ComponentModel.DataAnnotations;

namespace LMS.Dtos.Categories
{
    /// <summary>Data provided when updating a category.</summary>
	/// 
    public sealed record UpdateCategoryRequest
	{
		[Required]
		[StringLength(100)]
		public required string Name { get; init; }
	}
}

