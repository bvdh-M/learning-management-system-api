using System;
namespace LMS.Models
{
	public class CourseEnrollment
	{
		public long Id { get; set; }
		public long UserId { get; set; }
		public long CourseId { get; set; }
		public DateTimeOffset CreatedAt { get; set; }
		public decimal PricePaid { get; set; }
	}
}

