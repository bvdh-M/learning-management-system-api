using System;
namespace LMS.Models
{
	public class Module
	{
		public long Id { get; set; }
		public required string Title { get; set; }
		public long CourseId { get; set; }
		public int Position { get; set; }
	}
}

