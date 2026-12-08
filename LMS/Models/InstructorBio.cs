using System;
namespace LMS.Models
{
	public class InstructorBio
	{
		public long Id { get; set; }
		public long UserId { get; set; }
		public string? Bio { get; set; }
		public string? Qualification { get; set; }
		public string[] SocialLinks { get; set; } = Array.Empty<string>();
    }
}

