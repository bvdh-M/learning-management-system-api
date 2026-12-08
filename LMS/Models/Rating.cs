using System;
namespace LMS.Models
{
	public class Rating
	{
		public long Id { get; set; }
		public long CourseId { get; set; }
		public long UserId { get; set; }
		public int CourseRating { get; set; }
		public string? Review { get; set; }
		public DateTimeOffset CreatedAt { get; set; }

	}
}

