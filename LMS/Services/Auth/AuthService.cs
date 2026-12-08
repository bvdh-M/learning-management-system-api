using System;
using LMS.Models;
using LMS.Dtos.Auth;
using Microsoft.AspNetCore.Identity;

namespace LMS.Services.Auth
{
	public class AuthService:IAuthService
	{
		private readonly UserManager<ApplicationUser> _userManager;
        private readonly SignInManager<ApplicationUser> _signInManager;

        public AuthService(UserManager<ApplicationUser> userManager, SignInManager<ApplicationUser> signInManager)
		{
			_userManager = userManager;
			_signInManager = signInManager;
		}

        public Task<IdentityResult> RegisterAsync(RegisterRequest request)
        {
			var name = request.Name.Trim();

			var email = request.Email.Trim();

			var user = new ApplicationUser
			{
				Name = name,
				Email = email,
				UserName = email
			};

			return _userManager.CreateAsync(user, request.Password);
        }

        public Task<SignInResult> LoginAsync(LoginRequest request)
		{
			var email = request.Email.Trim();

			return _signInManager.PasswordSignInAsync(
				email,
				request.Password,
				isPersistent: false,
				lockoutOnFailure: true);
		}

        public Task LogoutAsync()
        {
            return _signInManager.SignOutAsync();
        }
    }
}

