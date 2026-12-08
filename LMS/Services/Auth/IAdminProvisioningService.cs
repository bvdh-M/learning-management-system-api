using System;
using Microsoft.AspNetCore.Identity;
namespace LMS.Services.Auth
{
	public interface IAdminProvisioningService
	{
		Task<IdentityResult> PromoteExistingUserToAdminAsync(string email);
        Task<IdentityResult> PromoteExistingUserToInstructorAsync(string email);
    }
}

