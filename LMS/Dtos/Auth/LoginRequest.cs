using System;
using System.ComponentModel.DataAnnotations;
namespace LMS.Dtos.Auth
{
	public sealed record LoginRequest
	{
		[Required]
		[EmailAddress]
		public required string Email { get; init; }

		[Required]
		public required string Password { get; init; }
	}
}

