using System;
namespace LMS.Models
{
	public class LessonProgress
	{
		public long Id { get; set; }
		public long LessonId { get; set; }
		public long UserId { get; set; }
		public int LastSeenSeconds { get; set; }
		public bool IsCompleted { get; set; }
	}
}

