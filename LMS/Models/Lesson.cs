using System;
namespace LMS.Models
{
	public class Lesson
	{
		public long Id { get; set; }
		public required string Title { get; set; }
		public string? VideoUrl { get; set; }
		public int VideoLength { get; set; }
		public long ModuleId { get; set; }
		public int Position { get; set; }
	}
}

