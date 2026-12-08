
using System;
using System.ComponentModel.DataAnnotations;
namespace LMS.Dtos.Auth
{
	public sealed record RegisterRequest
	{
		[Required]
		[StringLength(100)]
		public required string Name { get; init; }

		[Required]
		[EmailAddress]
		public required string Email { get; init; }

		[Required]
		[MinLength(12)]
		public required string Password { get; init; } 
	}
}
