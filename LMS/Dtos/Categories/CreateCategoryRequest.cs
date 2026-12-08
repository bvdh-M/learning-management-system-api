using System;
using System.ComponentModel.DataAnnotations;
namespace LMS.Dtos.Categories
{
	public class CreateCategoryRequest
	{
		[Required]
		[StringLength(100)]
		public required string Name { get; set; }
	}
}

