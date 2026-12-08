using System;
using LMS.Models;
using Microsoft.AspNetCore.Identity;

namespace LMS.Services.Auth
{
	public sealed class AdminProvisioningService : IAdminProvisioningService
    {
        private const string AdminRoleName = "Admin";
        private const string InstructorRoleName = "Instructor";

        private readonly UserManager<ApplicationUser> _userManager;
        private readonly RoleManager<IdentityRole<long>> _roleManager;

        public AdminProvisioningService(
            UserManager<ApplicationUser> userManager,
            RoleManager<IdentityRole<long>> roleManager)
        {
            _userManager = userManager;
            _roleManager = roleManager;
        }

        public Task<IdentityResult> PromoteExistingUserToAdminAsync(string email)
        {
            return PromoteExistingUserToRoleAsync(email, AdminRoleName);
        }

        public Task<IdentityResult> PromoteExistingUserToInstructorAsync(string email)
        {
            return PromoteExistingUserToRoleAsync(email, InstructorRoleName);
        }

        private async Task<IdentityResult> PromoteExistingUserToRoleAsync(
            string email,
            string roleName)
        {
            if (string.IsNullOrWhiteSpace(email))
            {
                return IdentityResult.Failed(new IdentityError
                {
                    Description = "A target email is required."
                });
            }

            var user = await _userManager.FindByEmailAsync(email.Trim());

            if (user is null)
            {
                return IdentityResult.Failed(new IdentityError
                {
                    Description = "No registered user exists with that email."
                });
            }

            if (!await _roleManager.RoleExistsAsync(roleName))
            {
                var roleResult = await _roleManager.CreateAsync(
                    new IdentityRole<long>(roleName));

                if (!roleResult.Succeeded)
                {
                    return roleResult;
                }
            }

            if (await _userManager.IsInRoleAsync(user, roleName))
            {
                return IdentityResult.Success;
            }

            return await _userManager.AddToRoleAsync(user, roleName);
        }
    }
}

