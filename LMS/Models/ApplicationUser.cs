using System;
using Microsoft.AspNetCore.Identity;
namespace LMS.Models
{
	public class ApplicationUser:IdentityUser<long>
	{
		
		public required  string Name { get; set; }
		
	}
}

