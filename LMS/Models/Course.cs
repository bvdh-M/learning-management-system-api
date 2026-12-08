using System;
namespace LMS.Models
{
	public class Course
	{
		public long Id { get; set; }

		public required string Title { get; set; }

		public decimal Price { get; set; }

		public long CategoryId { get; set; }

		public decimal AverageRating { get; set; }

		public int RatingCount { get; set; }


	}
}

