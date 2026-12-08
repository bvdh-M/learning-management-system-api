using System;
namespace LMS.Models
{
	public class Comment
	{
		public long Id { get; set; }
		public required string Content { get; set; }
		public DateTimeOffset CreatedAt { get; set; }
		public long UserId { get; set; }
		public long LessonId { get; set; }
		public long? ParentCommentId { get; set; }
        public DateTimeOffset? DeletedAt { get; set; }
    }
}

